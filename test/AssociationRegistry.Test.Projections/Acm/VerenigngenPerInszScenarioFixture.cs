namespace AssociationRegistry.Test.Projections.Acm;

using AssociationRegistry.Acm.Api.Projections;
using AssociationRegistry.Acm.Schema.VerenigingenPerInsz;
using Framework.Fixtures;
using JasperFx.Events.Daemon;
using Marten;

public class VerenigingenPerInszScenarioFixture<TScenario>(ProjectionContext context)
    : ScenarioFixture<TScenario, VerenigingenPerInszDocument, ProjectionContext>(context)
    where TScenario : InszScenarioBase, new()
{
    protected override IDocumentStore DocumentStore => Context.AcmStore;

    protected override async Task RefreshProjectionsAsync(IProjectionDaemon daemon) =>
        await daemon.RebuildProjectionAsync<VerenigingenPerInszProjection>(CancellationToken.None);

    protected override async Task<VerenigingenPerInszDocument> GetResultAsync(
        IDocumentSession session,
        TScenario scenario
    )
    {
        var docs = await session.Query<VerenigingenPerInszDocument>().ToListAsync();
        // A document without verenigingen is deleted; the ACM query then answers with an empty one, so do the same.
        return await session.Query<VerenigingenPerInszDocument>().SingleOrDefaultAsync(x => x.Insz == scenario.Insz)
            ?? new VerenigingenPerInszDocument { Insz = scenario.Insz };
    }
}

public class VerenigingenPerInszScenarioClassFixture<TScenario>
    : IClassFixture<VerenigingenPerInszScenarioFixture<TScenario>>
    where TScenario : InszScenarioBase, new() { }
