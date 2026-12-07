namespace AssociationRegistry.Test.Projections.PowerBiExport.Lidmaatschappen;

using AssociationRegistry.Events;
using DecentraalBeheer.Vereniging;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdVerlopen(PowerBiScenarioFixture<LidmaatschapWerdVerlopenScenario> fixture)
    : PowerBiScenarioClassFixture<LidmaatschapWerdVerlopenScenario>
{
    [Fact]
    public void ARecordIsStored_With_The_New_Status() =>
        fixture.Result.Lidmaatschappen.Single().Status.Should().Be(LidmaatschapStatus.Verlopen.Value);

    [Fact]
    public void ARecordIsStored_With_Historiek() =>
        fixture.Result.Historiek.Should().ContainSingle(x => x.EventType == nameof(LidmaatschapWerdVerlopen));
}
