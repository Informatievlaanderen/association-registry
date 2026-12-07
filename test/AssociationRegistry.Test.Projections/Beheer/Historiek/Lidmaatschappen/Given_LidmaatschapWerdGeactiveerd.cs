namespace AssociationRegistry.Test.Projections.Beheer.Historiek.Lidmaatschappen;

using Admin.Schema.Historiek;
using Events;
using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdGeactiveerd(
    BeheerHistoriekScenarioFixture<LidmaatschapWerdGeactiveerdScenario> fixture
) : BeheerHistoriekScenarioClassFixture<LidmaatschapWerdGeactiveerdScenario>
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
                    Beschrijving: "Lidmaatschap werd geactiveerd.",
                    nameof(LidmaatschapWerdGeactiveerd),
                    fixture.Scenario.LidmaatschapWerdGeactiveerd,
                    fixture.MetadataInitiator,
                    fixture.MetadataTijdstip
                )
            );
}
