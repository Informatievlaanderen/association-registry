namespace AssociationRegistry.Test.Projections.Beheer.Koepelrelaties;

using Admin.Schema.Constants;
using Admin.Schema.Koepelrelaties;
using DecentraalBeheer.Relatieaanvragen;
using DecentraalBeheer.Vereniging.Koepels;
using Scenario.Koepelrelaties;

[Collection(nameof(ProjectionContext))]
public class Given_KoepelMetLidEnSubvereniging(
    KoepelrelatieScenarioFixture<KoepelMetLidEnSubverenigingScenario> fixture
) : KoepelrelatieScenarioClassFixture<KoepelMetLidEnSubverenigingScenario>
{
    private KoepelMetLidEnSubverenigingScenario Scenario => fixture.Scenario;

    [Fact]
    public void Then_Every_Vereniging_Has_Koepelgegevens() =>
        fixture
            .Result.Verenigingen.Select(x => (x.VCode, x.Naam, x.Status))
            .Should()
            .BeEquivalentTo([
                (Scenario.Koepel.VCode, Scenario.Koepel.Naam, VerenigingStatus.Actief),
                (Scenario.Lid.VCode, Scenario.Lid.Naam, VerenigingStatus.Actief),
                (Scenario.Subvereniging.VCode, Scenario.Subvereniging.Naam, VerenigingStatus.Actief),
            ]);

    [Fact]
    public void Then_The_Koepel_Has_Its_Koepelgegevens()
    {
        var koepel = fixture.Result.Koepelgegevens(Scenario.Koepel.VCode)!;

        koepel.Koepelstatus.Should().Be(Koepelstatus.Koepel.Value);
        koepel.PrivacyVerklaringGeaccepteerd.Should().BeTrue();
    }

    [Fact]
    public void Then_A_Vereniging_Starts_As_NietBepaald() =>
        fixture.Result.Koepelgegevens(Scenario.Lid.VCode)!.Koepelstatus.Should().Be(Koepelstatus.NietBepaald.Value);

    [Fact]
    public void Then_The_Lidmaatschap_Is_A_Relatie_With_The_Naam_Of_The_Lid() =>
        fixture
            .Result.Lidmaatschappen(Scenario.Lid.VCode)
            .Should()
            .BeEquivalentTo([
                new KoepelrelatieDocument
                {
                    Id = KoepelrelatieDocument.LidmaatschapId(Scenario.Lid.VCode, 1),
                    KoepelVCode = Scenario.Koepel.VCode,
                    VCode = Scenario.Lid.VCode,
                    Relatietype = RelatieType.Lidmaatschap.Value,
                    Naam = Scenario.Lid.Naam,
                    Actief = true,
                    Verenigingsstatus = VerenigingStatus.Actief,
                },
            ]);

    [Fact]
    public void Then_The_Subvereniging_Is_An_Actieve_Relatie() =>
        fixture
            .Result.Subvereniging(Scenario.Subvereniging.VCode)
            .Should()
            .BeEquivalentTo(
                new KoepelrelatieDocument
                {
                    Id = KoepelrelatieDocument.SubverenigingId(Scenario.Subvereniging.VCode),
                    KoepelVCode = Scenario.Koepel.VCode,
                    VCode = Scenario.Subvereniging.VCode,
                    Relatietype = RelatieType.Subvereniging.Value,
                    Naam = Scenario.Subvereniging.Naam,
                    Actief = true,
                    Verenigingsstatus = VerenigingStatus.Actief,
                }
            );
}
