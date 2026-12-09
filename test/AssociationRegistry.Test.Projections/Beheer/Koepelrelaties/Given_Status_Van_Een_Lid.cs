namespace AssociationRegistry.Test.Projections.Beheer.Koepelrelaties;

using Admin.Schema.Constants;
using Scenario.Koepelrelaties;

[Collection(nameof(ProjectionContext))]
public class Given_LidWerdGestopt(KoepelrelatieScenarioFixture<LidWerdGestoptScenario> fixture)
    : KoepelrelatieScenarioClassFixture<LidWerdGestoptScenario>
{
    [Fact]
    public void Then_The_Vereniging_Is_Gestopt() =>
        fixture.Result.Koepelgegevens(fixture.Scenario.Basis.Lid.VCode)!.Status.Should().Be(VerenigingStatus.Gestopt);

    [Fact]
    public void Then_Every_Lidmaatschap_Has_Verenigingsstatus_Gestopt_Also_One_Added_After_The_Stopzetting() =>
        fixture
            .Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode)
            .Select(x => x.Verenigingsstatus)
            .Should()
            .Equal(VerenigingStatus.Gestopt, VerenigingStatus.Gestopt);

    [Fact]
    public void Then_Other_Relaties_Stay_Actief() =>
        fixture
            .Result.Subvereniging(fixture.Scenario.Basis.Subvereniging.VCode)!
            .Verenigingsstatus.Should()
            .Be(VerenigingStatus.Actief);
}

[Collection(nameof(ProjectionContext))]
public class Given_LidWerdGemarkeerdAlsDubbel(KoepelrelatieScenarioFixture<LidWerdGemarkeerdAlsDubbelScenario> fixture)
    : KoepelrelatieScenarioClassFixture<LidWerdGemarkeerdAlsDubbelScenario>
{
    [Fact]
    public void Then_The_Vereniging_Is_Dubbel() =>
        fixture.Result.Koepelgegevens(fixture.Scenario.Basis.Lid.VCode)!.Status.Should().Be(VerenigingStatus.Dubbel);

    [Fact]
    public void Then_The_Lidmaatschap_Has_Verenigingsstatus_Dubbel() =>
        fixture
            .Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode)
            .Single()
            .Verenigingsstatus.Should()
            .Be(VerenigingStatus.Dubbel);
}

[Collection(nameof(ProjectionContext))]
public class Given_MarkeringDubbelVanLidWerdGecorrigeerd(
    KoepelrelatieScenarioFixture<MarkeringDubbelVanLidWerdGecorrigeerdScenario> fixture
) : KoepelrelatieScenarioClassFixture<MarkeringDubbelVanLidWerdGecorrigeerdScenario>
{
    [Fact]
    public void Then_The_Vereniging_Has_Its_Vorige_Status() =>
        fixture.Result.Koepelgegevens(fixture.Scenario.Basis.Lid.VCode)!.Status.Should().Be(VerenigingStatus.Actief);

    [Fact]
    public void Then_The_Lidmaatschap_Has_Its_Vorige_Status() =>
        fixture
            .Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode)
            .Single()
            .Verenigingsstatus.Should()
            .Be(VerenigingStatus.Actief);
}

[Collection(nameof(ProjectionContext))]
public class Given_WeigeringDubbelVanLidWerdVerwerkt(
    KoepelrelatieScenarioFixture<WeigeringDubbelVanLidWerdVerwerktScenario> fixture
) : KoepelrelatieScenarioClassFixture<WeigeringDubbelVanLidWerdVerwerktScenario>
{
    [Fact]
    public void Then_The_Lidmaatschap_Has_Its_Vorige_Status() =>
        fixture
            .Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode)
            .Single()
            .Verenigingsstatus.Should()
            .Be(VerenigingStatus.Actief);
}

[Collection(nameof(ProjectionContext))]
public class Given_LidWerdVerwijderd(KoepelrelatieScenarioFixture<LidWerdVerwijderdScenario> fixture)
    : KoepelrelatieScenarioClassFixture<LidWerdVerwijderdScenario>
{
    [Fact]
    public void Then_The_Vereniging_Is_Deleted() =>
        fixture.Result.Koepelgegevens(fixture.Scenario.Basis.Lid.VCode).Should().BeNull();

    [Fact]
    public void Then_Its_Relaties_Are_Deleted() =>
        fixture.Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode).Should().BeEmpty();

    [Fact]
    public void Then_The_Koepel_Stays() =>
        fixture.Result.Koepelgegevens(fixture.Scenario.Basis.Koepel.VCode).Should().NotBeNull();
}

[Collection(nameof(ProjectionContext))]
public class Given_LidWerdSamengevoegdMetAuthentiekeVereniging(
    KoepelrelatieScenarioFixture<LidWerdSamengevoegdMetAuthentiekeVerenigingScenario> fixture
) : KoepelrelatieScenarioClassFixture<LidWerdSamengevoegdMetAuthentiekeVerenigingScenario>
{
    private string Authentieke => fixture.Scenario.Authentieke.VCode;

    [Fact]
    public void Then_The_Authentieke_Vereniging_Is_Lid_Of_The_Koepel()
    {
        var lidmaatschap = fixture.Result.Lidmaatschappen(Authentieke).Single();

        lidmaatschap.KoepelVCode.Should().Be(fixture.Scenario.Basis.Koepel.VCode);
        lidmaatschap.Naam.Should().Be(fixture.Scenario.Authentieke.Naam);
        lidmaatschap.Verenigingsstatus.Should().Be(VerenigingStatus.Actief);
    }

    [Fact]
    public void Then_The_Authentieke_Vereniging_Is_Subvereniging_Of_The_Koepel() =>
        fixture.Result.Subvereniging(Authentieke)!.KoepelVCode.Should().Be(fixture.Scenario.Basis.Koepel.VCode);

    [Fact]
    public void Then_The_Lidmaatschap_Of_The_Dubbele_Vereniging_Stays_As_Dubbel() =>
        fixture
            .Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode)
            .Single()
            .Verenigingsstatus.Should()
            .Be(VerenigingStatus.Dubbel);
}
