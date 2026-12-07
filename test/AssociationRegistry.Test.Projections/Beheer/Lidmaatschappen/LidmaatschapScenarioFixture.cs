namespace AssociationRegistry.Test.Projections.Beheer.Lidmaatschappen;

using Admin.ProjectionHost.Projections.Lidmaatschappen;
using Admin.Schema.Lidmaatschappen;
using Framework.Fixtures;
using JasperFx.Events.Daemon;
using Marten;

public class LidmaatschapScenarioFixture<TScenario>(ProjectionContext context)
    : ScenarioFixture<TScenario, LidmaatschapDocument[], ProjectionContext>(context)
    where TScenario : IScenario, new()
{
    protected override IDocumentStore DocumentStore => Context.AdminStore;

    protected override async Task RefreshProjectionsAsync(IProjectionDaemon daemon) =>
        await daemon.RebuildProjectionAsync<LidmaatschapProjection>(CancellationToken.None);

    protected override async Task<LidmaatschapDocument[]> GetResultAsync(
        IDocumentSession session,
        TScenario scenario
    ) =>
        (await session.Query<LidmaatschapDocument>().Where(x => x.VCode == scenario.AggregateId).ToListAsync())
            .OrderBy(x => x.LidmaatschapId)
            .ToArray();
}

public class LidmaatschapScenarioClassFixture<TScenario> : IClassFixture<LidmaatschapScenarioFixture<TScenario>>
    where TScenario : IScenario, new() { }
