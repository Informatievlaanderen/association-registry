namespace AssociationRegistry.Test.Projections.Beheer.Historiek.Koepels;

using Admin.Schema.Historiek;
using Events;
using Scenario.Koepels;

[Collection(nameof(ProjectionContext))]
public class Given_KoepelstatusWerdTerugGezetNaarOnbekend(
    BeheerHistoriekScenarioFixture<KoepelstatusWerdTerugGezetNaarOnbekendScenario> fixture
) : BeheerHistoriekScenarioClassFixture<KoepelstatusWerdTerugGezetNaarOnbekendScenario>
{
    [Fact]
    public void Metadata_Is_Updated() => fixture.Result.Metadata.Version.Should().Be(3);

    [Fact]
    public void Document_Is_Updated() =>
        fixture
            .Result.Gebeurtenissen.Last()
            .Should()
            .BeEquivalentTo(
                new BeheerVerenigingHistoriekGebeurtenis(
                    Beschrijving: "Koepelstatus werd teruggezet naar onbekend.",
                    nameof(KoepelstatusWerdTerugGezetNaarOnbekend),
                    fixture.Scenario.KoepelstatusWerdTerugGezetNaarOnbekend,
                    fixture.MetadataInitiator,
                    fixture.MetadataTijdstip
                )
            );
}
