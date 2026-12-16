namespace AssociationRegistry.Test.Projections.Beheer.Koepelrelaties;

using DecentraalBeheer.Vereniging.Koepels;
using Scenario.Koepelrelaties;

[Collection(nameof(ProjectionContext))]
public class Given_NaamVanLidWerdGewijzigd(KoepelrelatieScenarioFixture<NaamVanLidWerdGewijzigdScenario> fixture)
    : KoepelrelatieScenarioClassFixture<NaamVanLidWerdGewijzigdScenario>
{
    private string NieuweNaam => fixture.Scenario.NaamWerdGewijzigd.Naam;

    [Fact]
    public void Then_The_Vereniging_Has_The_New_Naam() =>
        fixture.Result.Koepelgegevens(fixture.Scenario.Basis.Lid.VCode)!.Naam.Should().Be(NieuweNaam);

    [Fact]
    public void Then_The_Relatie_Has_The_New_Naam() =>
        fixture.Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode).Single().Naam.Should().Be(NieuweNaam);

    [Fact]
    public void Then_Other_Relaties_Keep_Their_Naam() =>
        fixture
            .Result.Subvereniging(fixture.Scenario.Basis.Subvereniging.VCode)!
            .Naam.Should()
            .Be(fixture.Scenario.Basis.Subvereniging.Naam);
}

[Collection(nameof(ProjectionContext))]
public class Given_NaamVanLidWerdGewijzigdInKbo(
    KoepelrelatieScenarioFixture<NaamVanLidWerdGewijzigdInKboScenario> fixture
) : KoepelrelatieScenarioClassFixture<NaamVanLidWerdGewijzigdInKboScenario>
{
    private string NieuweNaam => fixture.Scenario.NaamWerdGewijzigdInKbo.Naam;

    [Fact]
    public void Then_The_Vereniging_Has_The_New_Naam() =>
        fixture.Result.Koepelgegevens(fixture.Scenario.LidUitKbo.VCode)!.Naam.Should().Be(NieuweNaam);

    [Fact]
    public void Then_The_Relatie_Has_The_New_Naam() =>
        fixture.Result.Lidmaatschappen(fixture.Scenario.LidUitKbo.VCode).Single().Naam.Should().Be(NieuweNaam);

    [Fact]
    public void Then_Other_Relaties_Keep_Their_Naam() =>
        fixture
            .Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode)
            .Single()
            .Naam.Should()
            .Be(fixture.Scenario.Basis.Lid.Naam);
}

[Collection(nameof(ProjectionContext))]
public class Given_NaamVanKoepelWerdGewijzigdInKbo(
    KoepelrelatieScenarioFixture<NaamVanKoepelWerdGewijzigdInKboScenario> fixture
) : KoepelrelatieScenarioClassFixture<NaamVanKoepelWerdGewijzigdInKboScenario>
{
    [Fact]
    public void Then_The_Koepel_Has_The_New_Naam() =>
        fixture
            .Result.Koepelgegevens(fixture.Scenario.Basis.Koepel.VCode)!
            .Naam.Should()
            .Be(fixture.Scenario.NaamWerdGewijzigdInKbo.Naam);

    [Fact]
    public void Then_Its_Leden_And_Subverenigingen_Keep_Their_Naam()
    {
        fixture
            .Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode)
            .Single()
            .Naam.Should()
            .Be(fixture.Scenario.Basis.Lid.Naam);

        fixture
            .Result.Subvereniging(fixture.Scenario.Basis.Subvereniging.VCode)!
            .Naam.Should()
            .Be(fixture.Scenario.Basis.Subvereniging.Naam);
    }
}

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdGewijzigd(KoepelrelatieScenarioFixture<LidmaatschapWerdGewijzigdScenario> fixture)
    : KoepelrelatieScenarioClassFixture<LidmaatschapWerdGewijzigdScenario>
{
    [Fact]
    public void Then_The_Verlopen_Lidmaatschap_Is_Not_Actief() =>
        fixture.Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode).Single().Actief.Should().BeFalse();
}

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdVerwijderd(KoepelrelatieScenarioFixture<LidmaatschapWerdVerwijderdScenario> fixture)
    : KoepelrelatieScenarioClassFixture<LidmaatschapWerdVerwijderdScenario>
{
    [Fact]
    public void Then_The_Relatie_Is_Deleted() =>
        fixture.Result.Lidmaatschappen(fixture.Scenario.Basis.Lid.VCode).Should().BeEmpty();

    [Fact]
    public void Then_The_Subvereniging_Stays() =>
        fixture.Result.Subvereniging(fixture.Scenario.Basis.Subvereniging.VCode).Should().NotBeNull();
}

[Collection(nameof(ProjectionContext))]
public class Given_SubverenigingRelatieWerdGewijzigd(
    KoepelrelatieScenarioFixture<SubverenigingRelatieWerdGewijzigdScenario> fixture
) : KoepelrelatieScenarioClassFixture<SubverenigingRelatieWerdGewijzigdScenario>
{
    [Fact]
    public void Then_The_Subvereniging_Belongs_To_The_Other_Koepel() =>
        fixture
            .Result.Subvereniging(fixture.Scenario.Basis.Subvereniging.VCode)!
            .KoepelVCode.Should()
            .Be(fixture.Scenario.AndereKoepel.VCode);
}

[Collection(nameof(ProjectionContext))]
public class Given_SubtypeWerdTerugGezetNaarNietBepaald(
    KoepelrelatieScenarioFixture<SubtypeWerdTerugGezetNaarNietBepaaldScenario> fixture
) : KoepelrelatieScenarioClassFixture<SubtypeWerdTerugGezetNaarNietBepaaldScenario>
{
    [Fact]
    public void Then_The_Subvereniging_Relatie_Is_Deleted() =>
        fixture.Result.Subvereniging(fixture.Scenario.Basis.Subvereniging.VCode).Should().BeNull();
}

[Collection(nameof(ProjectionContext))]
public class Given_SubtypeWerdVerfijndNaarFeitelijkeVereniging(
    KoepelrelatieScenarioFixture<SubtypeWerdVerfijndNaarFeitelijkeVerenigingScenario> fixture
) : KoepelrelatieScenarioClassFixture<SubtypeWerdVerfijndNaarFeitelijkeVerenigingScenario>
{
    [Fact]
    public void Then_The_Subvereniging_Relatie_Is_Deleted() =>
        fixture.Result.Subvereniging(fixture.Scenario.Basis.Subvereniging.VCode).Should().BeNull();
}

[Collection(nameof(ProjectionContext))]
public class Given_KoepelWerdOnbekend(KoepelrelatieScenarioFixture<KoepelWerdOnbekendScenario> fixture)
    : KoepelrelatieScenarioClassFixture<KoepelWerdOnbekendScenario>
{
    [Fact]
    public void Then_The_Koepelgegevens_Are_Changed()
    {
        var koepel = fixture.Result.Koepelgegevens(fixture.Scenario.Basis.Koepel.VCode)!;

        koepel.Koepelstatus.Should().Be(Koepelstatus.Onbekend.Value);
        koepel.PrivacyVerklaringGeaccepteerd.Should().BeFalse();
    }

    [Fact]
    public void Then_The_Relaties_Stay() => fixture.Result.Relaties.Should().HaveCount(2);
}
