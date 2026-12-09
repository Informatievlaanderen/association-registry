namespace AssociationRegistry.Test.Projections.Beheer.Koepelrelaties;

using Admin.Schema.Constants;
using Admin.Schema.Koepelrelaties;
using Marten;
using Scenario.Koepelrelaties;

/// <summary>The filters run in Postgres.</summary>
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
    public async Task Then_Actief_Gives_The_Actieve_Relaties_Whatever_The_Verenigingsstatus()
    {
        await using var session = fixture.Context.AdminStore.QuerySession();

        var vCodes = await session
            .Query<KoepelrelatieDocument>()
            .Where(x => x.KoepelVCode == Scenario.Basis.Koepel.VCode)
            .Where(x => x.Actief)
            .Select(x => x.VCode)
            .ToListAsync();

        vCodes
            .Should()
            .BeEquivalentTo(
                Scenario.Basis.Lid.VCode,
                Scenario.Basis.Subvereniging.VCode,
                Scenario.Actief.VCode,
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
            .Where(x => x.Actief)
            .Where(KoepelrelatieDocument.VerenigingIsActief)
            .Select(x => x.VCode)
            .ToListAsync();

        fixture
            .Result.Lidmaatschappen(Scenario.ActiefMaarGestopt.VCode)
            .Single()
            .Verenigingsstatus.Should()
            .Be(VerenigingStatus.Gestopt);
        vCodes.Should().NotContain(Scenario.ActiefMaarGestopt.VCode).And.HaveCount(4);
    }

    private bool Actief(string vCode) => fixture.Result.Lidmaatschappen(vCode).Single().Actief;
}
