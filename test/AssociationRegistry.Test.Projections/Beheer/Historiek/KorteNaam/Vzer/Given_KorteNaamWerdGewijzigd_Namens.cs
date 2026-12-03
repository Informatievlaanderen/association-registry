namespace AssociationRegistry.Test.Projections.Beheer.Historiek.KorteNaam.Vzer;

using Admin.Schema.Historiek;
using AssociationRegistry.Test.Projections.Scenario.KorteNaamWerdGewijzigd.Vzer;
using Events;

/// <summary>The historiek shows on whose behalf an action was done: the vereniging from vr-namens.</summary>
[Collection(nameof(ProjectionContext))]
public class Given_KorteNaamWerdGewijzigd_Namens(
    BeheerHistoriekScenarioFixture<KorteNaamWerdGewijzigdNamensScenario> fixture
) : BeheerHistoriekScenarioClassFixture<KorteNaamWerdGewijzigdNamensScenario>
{
    [Fact]
    public void Document_Holds_The_Vereniging_From_Vr_Namens() =>
        fixture
            .Result.Gebeurtenissen.Last()
            .Should()
            .BeEquivalentTo(
                new BeheerVerenigingHistoriekGebeurtenis(
                    Beschrijving: $"Korte naam werd gewijzigd naar '{fixture.Scenario.KorteNaamWerdGewijzigd.KorteNaam}'.",
                    nameof(KorteNaamWerdGewijzigd),
                    fixture.Scenario.KorteNaamWerdGewijzigd,
                    fixture.MetadataInitiator,
                    fixture.MetadataTijdstip,
                    fixture.Scenario.Namens
                )
            );
}
