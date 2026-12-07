namespace AssociationRegistry.Test.Projections.Publiek.Zoeken.Lidmaatschap;

using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdVerlopen(PubliekZoekenScenarioFixture<LidmaatschapWerdVerlopenScenario> fixture)
    : PubliekZoekenScenarioClassFixture<LidmaatschapWerdVerlopenScenario>
{
    [Fact]
    public void Document_Has_The_New_Status()
    {
        var lidmaatschap = fixture.Scenario.ExpectedLidmaatschap;

        fixture
            .Result.Lidmaatschappen.Single(x => x.LidmaatschapId == lidmaatschap.LidmaatschapId)
            .Status.Should()
            .Be(lidmaatschap.Status);
    }

    [Fact]
    public void The_Other_Lidmaatschap_Is_Kept() => fixture.Result.Lidmaatschappen.Should().HaveCount(2);
}
