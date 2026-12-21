namespace AssociationRegistry.Test.Projections.Acm.Vertegenwoordigers;

using AssociationRegistry.Acm.Schema.VerenigingenPerInsz;
using Marten;
using Scenario.VertegenwoordigerPersoonsgegevens;

// VR-08: a gestopte vereniging stays in ACM until the bewaartermijn of the vertegenwoordiger expires.
[Collection(nameof(ProjectionContext))]
public class Given_BewaartermijnVerlopen_Na_Stopzetting(
    VerenigingenPerInszScenarioFixture<BewaartermijnVerlopenNaStopzettingScenario> fixture
) : VerenigingenPerInszScenarioClassFixture<BewaartermijnVerlopenNaStopzettingScenario>
{
    [Fact]
    public async ValueTask Then_The_Document_Of_The_Insz_Is_Deleted()
    {
        await using var session = fixture.Context.AcmStore.LightweightSession();

        var document = await session
            .Query<VerenigingenPerInszDocument>()
            .SingleOrDefaultAsync(x => x.Insz == fixture.Scenario.Insz);

        document.Should().BeNull();
    }

    [Fact]
    public async ValueTask Then_The_Other_Vertegenwoordigers_Still_Find_The_Vereniging()
    {
        await using var session = fixture.Context.AcmStore.LightweightSession();

        foreach (var andere in fixture.Scenario.AndereVertegenwoordigers)
        {
            var document = await session.Query<VerenigingenPerInszDocument>().SingleAsync(x => x.Insz == andere.Insz);

            document.Verenigingen.Should().ContainSingle(v => v.VCode == fixture.Scenario.AggregateId);
        }
    }
}
