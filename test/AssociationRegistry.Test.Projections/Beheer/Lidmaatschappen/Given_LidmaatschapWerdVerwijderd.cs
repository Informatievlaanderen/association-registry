namespace AssociationRegistry.Test.Projections.Beheer.Lidmaatschappen;

using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdVerwijderd(LidmaatschapScenarioFixture<LidmaatschapWerdVerwijderdScenario> fixture)
    : LidmaatschapScenarioClassFixture<LidmaatschapWerdVerwijderdScenario>
{
    [Fact]
    public void Then_The_Document_Is_Deleted() =>
        fixture
            .Result.Select(x => x.LidmaatschapId)
            .Should()
            .NotContain(fixture.Scenario.LidmaatschapWerdVerwijderd.Lidmaatschap.LidmaatschapId);
}
