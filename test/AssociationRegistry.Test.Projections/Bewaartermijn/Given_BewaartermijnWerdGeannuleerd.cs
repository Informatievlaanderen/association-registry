namespace AssociationRegistry.Test.Projections.Bewaartermijn;

using Admin.Schema.Bewaartermijn;
using Formats;
using Framework.Fixtures;
using Scenario.Bewaartermijnen;

[Collection(nameof(ProjectionContext))]
public class Given_BewaartermijnWerdGeannuleerd(
    BewaartermijnScenarioFixture<BewaartermijnWerdGeannuleerdScenario> fixture
) : BewaartermijnScenarioClassFixture<BewaartermijnWerdGeannuleerdScenario>
{
    [Fact]
    public void Then_The_Status_Is_Geannuleerd()
    {
        fixture.Result.Status.Should().Be(BewaartermijnStatus.StatusGeannuleerd.Naam);
        fixture.Result.Vervaldag.Should().Be(fixture.Scenario.BewaartermijnWerdGestartV2.Vervaldag);

        fixture
            .Result.Gebeurtenissen.Should()
            .BeEquivalentTo(
                [
                    new BewaartermijnGebeurtenis(
                        BewaartermijnStatus.StatusGepland.Naam,
                        fixture.MetadataTijdstip.ToInstant()
                    ),
                    new BewaartermijnGebeurtenis(
                        BewaartermijnStatus.StatusGeannuleerd.Naam,
                        fixture.MetadataTijdstip.ToInstant()
                    ),
                ],
                options => options.WithStrictOrdering()
            );
    }
}

[Collection(nameof(ProjectionContext))]
public class Given_BewaartermijnWerdHerstart(BewaartermijnScenarioFixture<BewaartermijnWerdHerstartScenario> fixture)
    : BewaartermijnScenarioClassFixture<BewaartermijnWerdHerstartScenario>
{
    [Fact]
    public void Then_It_Is_Gepland_With_The_New_Vervaldag_And_Reden()
    {
        fixture.Result.Status.Should().Be(BewaartermijnStatus.StatusGepland.Naam);
        fixture.Result.Vervaldag.Should().Be(fixture.Scenario.Herstart.Vervaldag);
        fixture.Result.Reden.Should().Be(fixture.Scenario.Herstart.Reden);

        fixture
            .Result.Gebeurtenissen.Select(x => x.Status)
            .Should()
            .Equal(
                BewaartermijnStatus.StatusGepland.Naam,
                BewaartermijnStatus.StatusGeannuleerd.Naam,
                BewaartermijnStatus.StatusGepland.Naam
            );
    }
}
