namespace AssociationRegistry.Test.Projections.Beheer.Lidmaatschappen;

using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdToegevoegd_Met_Null_Dates(
    LidmaatschapScenarioFixture<LidmaatschapWerdToegevoegdMetNullDatesScenario> fixture
) : LidmaatschapScenarioClassFixture<LidmaatschapWerdToegevoegdMetNullDatesScenario>
{
    [Fact]
    public void Then_The_Datums_Are_Null()
    {
        var actual = fixture.Result.Single();

        actual.Van.Should().BeNull();
        actual.Tot.Should().BeNull();
    }
}
