namespace AssociationRegistry.Test.Projections.Beheer.Koepelrelaties;

using Admin.ProjectionHost.Projections.Koepelrelaties;
using Admin.Schema.Koepelrelaties;
using DecentraalBeheer.Relatieaanvragen;
using Framework.Fixtures;
using JasperFx.Events.Daemon;
using Marten;

public record KoepelrelatieResult(KoepelgegevensDocument[] Verenigingen, KoepelrelatieDocument[] Relaties)
{
    public KoepelgegevensDocument? Koepelgegevens(string vCode) => Verenigingen.SingleOrDefault(x => x.VCode == vCode);

    public KoepelrelatieDocument[] Lidmaatschappen(string vCode) =>
        Relaties.Where(x => x.VCode == vCode && x.Relatietype == RelatieType.Lidmaatschap.Value).ToArray();

    public KoepelrelatieDocument? Subvereniging(string vCode) =>
        Relaties.SingleOrDefault(x => x.VCode == vCode && x.Relatietype == RelatieType.Subvereniging.Value);
}

public class KoepelrelatieScenarioFixture<TScenario>(ProjectionContext context)
    : ScenarioFixture<TScenario, KoepelrelatieResult, ProjectionContext>(context)
    where TScenario : IScenario, new()
{
    protected override IDocumentStore DocumentStore => Context.AdminStore;

    protected override async Task RefreshProjectionsAsync(IProjectionDaemon daemon) =>
        await daemon.RebuildProjectionAsync<KoepelrelatieProjection>(CancellationToken.None);

    protected override async Task<KoepelrelatieResult> GetResultAsync(IDocumentSession session, TScenario scenario) =>
        new(
            (await session.Query<KoepelgegevensDocument>().ToListAsync()).ToArray(),
            (await session.Query<KoepelrelatieDocument>().ToListAsync()).ToArray()
        );
}

public class KoepelrelatieScenarioClassFixture<TScenario> : IClassFixture<KoepelrelatieScenarioFixture<TScenario>>
    where TScenario : IScenario, new() { }
