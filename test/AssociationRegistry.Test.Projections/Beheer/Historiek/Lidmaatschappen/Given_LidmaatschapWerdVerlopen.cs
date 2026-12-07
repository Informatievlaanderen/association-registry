namespace AssociationRegistry.Test.Projections.Beheer.Historiek.Lidmaatschappen;

using Admin.Schema.Historiek;
using Events;
using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdVerlopen(BeheerHistoriekScenarioFixture<LidmaatschapWerdVerlopenScenario> fixture)
    : BeheerHistoriekScenarioClassFixture<LidmaatschapWerdVerlopenScenario>
{
    [Fact]
    public void Metadata_Is_Updated() => fixture.Result.Metadata.Version.Should().Be(4);

    [Fact]
    public void Document_Is_Updated() =>
        fixture
            .Result.Gebeurtenissen.Last()
            .Should()
            .BeEquivalentTo(
                new BeheerVerenigingHistoriekGebeurtenis(
                    Beschrijving: "Lidmaatschap werd verlopen.",
                    nameof(LidmaatschapWerdVerlopen),
                    fixture.Scenario.LidmaatschapWerdVerlopen,
                    fixture.MetadataInitiator,
                    fixture.MetadataTijdstip
                )
            );
}
