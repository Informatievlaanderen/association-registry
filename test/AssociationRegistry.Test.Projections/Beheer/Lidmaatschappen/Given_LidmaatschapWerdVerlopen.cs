namespace AssociationRegistry.Test.Projections.Beheer.Lidmaatschappen;

using DecentraalBeheer.Vereniging;
using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdVerlopen(LidmaatschapScenarioFixture<LidmaatschapWerdVerlopenScenario> fixture)
    : LidmaatschapScenarioClassFixture<LidmaatschapWerdVerlopenScenario>
{
    [Fact]
    public void Then_The_Document_Has_The_New_Status()
    {
        var lidmaatschap = fixture.Scenario.ExpectedLidmaatschap;
        var actual = fixture.Result.Single(x => x.LidmaatschapId == lidmaatschap.LidmaatschapId);

        actual
            .Should()
            .BeEquivalentTo(Given_LidmaatschapWerdToegevoegd.Expected(fixture.Scenario.AggregateId, lidmaatschap));
        actual.Status.Should().Be(LidmaatschapStatus.Verlopen.Value);
    }
}
