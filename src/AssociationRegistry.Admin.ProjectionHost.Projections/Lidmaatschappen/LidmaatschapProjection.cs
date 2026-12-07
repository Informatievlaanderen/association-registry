namespace AssociationRegistry.Admin.ProjectionHost.Projections.Lidmaatschappen;

using DecentraalBeheer.Vereniging;
using Events;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten;
using Marten.Events.Projections;
using Schema.Lidmaatschappen;

/// <summary>
///     The lidmaatschappen with their status and datums, for the job of the scheduled host. Toegevoegd and gewijzigd
///     store the whole lidmaatschap; geactiveerd and verlopen only change its status.
/// </summary>
public partial class LidmaatschapProjection : EventProjection
{
    public static readonly ShardName ShardName = new("beheer.postgres.lidmaatschap");

    public LidmaatschapProjection()
    {
        Name = ShardName.Name;
        Options.BatchSize = 1;
        Options.EnableDocumentTrackingByIdentity = true;
        Options.DeleteViewTypeOnTeardown<LidmaatschapDocument>();
    }

    public void Project(IEvent<LidmaatschapWerdToegevoegd> @event, IDocumentOperations ops) =>
        ops.Store(Map(@event.StreamKey!, @event.Data.Lidmaatschap));

    public void Project(IEvent<LidmaatschapWerdGewijzigd> @event, IDocumentOperations ops) =>
        ops.Store(Map(@event.StreamKey!, @event.Data.Lidmaatschap));

    public Task Project(IEvent<LidmaatschapWerdGeactiveerd> @event, IDocumentOperations ops) =>
        WijzigStatus(@event.StreamKey!, @event.Data.LidmaatschapId, LidmaatschapStatus.Actief, ops);

    public Task Project(IEvent<LidmaatschapWerdVerlopen> @event, IDocumentOperations ops) =>
        WijzigStatus(@event.StreamKey!, @event.Data.LidmaatschapId, LidmaatschapStatus.Verlopen, ops);

    private static async Task WijzigStatus(
        string vCode,
        int lidmaatschapId,
        LidmaatschapStatus status,
        IDocumentOperations ops
    )
    {
        var document = await ops.LoadAsync<LidmaatschapDocument>(LidmaatschapDocument.CreateId(vCode, lidmaatschapId));

        if (document is null)
            return;

        document.Status = status.Value;
        ops.Store(document);
    }

    public void Project(IEvent<LidmaatschapWerdVerwijderd> @event, IDocumentOperations ops) =>
        ops.Delete<LidmaatschapDocument>(
            LidmaatschapDocument.CreateId(@event.StreamKey!, @event.Data.Lidmaatschap.LidmaatschapId)
        );

#pragma warning disable CS0618
    /// <summary>
    ///     Overgenomen and verruimde lidmaatschappen become lidmaatschappen of the authentieke vereniging, so they are also
    ///     activated and expired. The lidmaatschappen of the dubbele vereniging stay.
    /// </summary>
    public void Project(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        IDocumentOperations ops
    )
    {
        foreach (var lidmaatschap in @event.Data.OvergenomenGegevens.Lidmaatschappen.Select(x => x.NieuweWaarde))
            ops.Store(Map(@event.StreamKey!, lidmaatschap));
    }
#pragma warning restore CS0618

    public void Project(IEvent<VerenigingWerdVerwijderd> @event, IDocumentOperations ops)
    {
        var vCode = @event.StreamKey!;
        ops.DeleteWhere<LidmaatschapDocument>(x => x.VCode == vCode);
    }

    public void Project(IEvent<Archived> @event, IDocumentOperations ops)
    {
        var vCode = @event.StreamKey!;
        ops.DeleteWhere<LidmaatschapDocument>(x => x.VCode == vCode);
    }

    private static LidmaatschapDocument Map(string vCode, Registratiedata.Lidmaatschap lidmaatschap) =>
        new()
        {
            Id = LidmaatschapDocument.CreateId(vCode, lidmaatschap.LidmaatschapId),
            VCode = vCode,
            LidmaatschapId = lidmaatschap.LidmaatschapId,
            Status = lidmaatschap.Status,
            Van = lidmaatschap.DatumVan,
            Tot = lidmaatschap.DatumTot,
        };
}
