namespace AssociationRegistry.Test.Projections.Beheer.Koepelrelaties;

using Admin.Schema.Constants;
using Admin.Schema.Koepelrelaties;
using Marten;
using Scenario.Koepelrelaties;

/// <summary>The filters run in Postgres, where a comparison with NULL is never true.</summary>
[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapStatussen(KoepelrelatieScenarioFixture<LidmaatschapStatussenScenario> fixture)
    : KoepelrelatieScenarioClassFixture<LidmaatschapStatussenScenario>
{
    private LidmaatschapStatussenScenario Scenario => fixture.Scenario;

    [Fact]
    public void Then_Only_A_Lidmaatschap_With_Status_Actief_Is_Actief()
    {
        Actief(Scenario.Actief.VCode).Should().BeTrue();
        Actief(Scenario.Gepland.VCode).Should().BeFalse();
        Actief(Scenario.Verlopen.VCode).Should().BeFalse();
    }

    [Fact]
    public void Then_The_Nightly_Job_Changes_Actief()
    {
        Actief(Scenario.GeactiveerdDoorJob.VCode).Should().BeTrue();
        Actief(Scenario.VerlopenDoorJob.VCode).Should().BeFalse();
    }

    [Fact]
    public void Then_A_Subvereniging_Is_Actief() =>
        fixture.Result.Subvereniging(Scenario.Basis.Subvereniging.VCode)!.Actief.Should().BeTrue();

    [Fact]
    public void Then_The_Relatie_Has_The_Datums_Of_The_Lidmaatschap()
    {
        var relatie = fixture.Result.Lidmaatschappen(Scenario.ActiefTotVandaag.VCode).Single();

        relatie.Van.Should().BeNull();
        relatie.Tot.Should().Be(LidmaatschapStatussenScenario.Vandaag);
    }

    [Fact]
    public async Task Then_IsActiefOp_Needs_Status_Actief_And_The_Datums_Whatever_The_Verenigingsstatus()
    {
        await using var session = fixture.Context.AdminStore.QuerySession();

        var vCodes = await session
            .Query<KoepelrelatieDocument>()
            .Where(x => x.KoepelVCode == Scenario.Basis.Koepel.VCode)
            .Where(KoepelrelatieDocument.IsActiefOp(LidmaatschapStatussenScenario.Vandaag))
            .Select(x => x.VCode)
            .ToListAsync();

        // Not ActiefMaarTotGisteren and GeplandMaarVanVandaag: the job did not run yet.
        vCodes
            .Should()
            .BeEquivalentTo(
                Scenario.Basis.Lid.VCode,
                Scenario.Basis.Subvereniging.VCode,
                Scenario.Actief.VCode,
                Scenario.ActiefTotVandaag.VCode,
                Scenario.GeactiveerdDoorJob.VCode,
                Scenario.ActiefMaarGestopt.VCode
            );
    }

    [Fact]
    public async Task Then_VerenigingIsActief_Leaves_Out_A_Gestopte_Vereniging()
    {
        await using var session = fixture.Context.AdminStore.QuerySession();

        var vCodes = await session
            .Query<KoepelrelatieDocument>()
            .Where(x => x.KoepelVCode == Scenario.Basis.Koepel.VCode)
            .Where(KoepelrelatieDocument.IsActiefOp(LidmaatschapStatussenScenario.Vandaag))
            .Where(KoepelrelatieDocument.VerenigingIsActief)
            .Select(x => x.VCode)
            .ToListAsync();

        fixture
            .Result.Lidmaatschappen(Scenario.ActiefMaarGestopt.VCode)
            .Single()
            .Verenigingsstatus.Should()
            .Be(VerenigingStatus.Gestopt);
        vCodes.Should().NotContain(Scenario.ActiefMaarGestopt.VCode).And.HaveCount(5);
    }

    private bool Actief(string vCode) => fixture.Result.Lidmaatschappen(vCode).Single().Actief;
}
