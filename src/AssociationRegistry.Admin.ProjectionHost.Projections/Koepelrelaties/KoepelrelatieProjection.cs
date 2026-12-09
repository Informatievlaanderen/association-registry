namespace AssociationRegistry.Admin.ProjectionHost.Projections.Koepelrelaties;

using DecentraalBeheer.Relatieaanvragen;
using DecentraalBeheer.Vereniging.Koepels;
using Events;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten;
using Marten.Events.Projections;
using Schema;
using Schema.Constants;
using Schema.Koepelrelaties;
using IEvent = JasperFx.Events.IEvent;
using LidmaatschapStatus = DecentraalBeheer.Vereniging.LidmaatschapStatus;

/// <summary>
///     The leden and subverenigingen of every koepel, one document per relatie, and the koepelgegevens of every
///     vereniging. The events come from many streams: a relatie lives on the stream of the lid or the subvereniging,
///     and takes the naam and status of that vereniging from its koepelgegevens.
/// </summary>
public partial class KoepelrelatieProjection : EventProjection
{
    public static readonly ShardName ShardName = new("beheer.postgres.koepelrelatie");

    public KoepelrelatieProjection()
    {
        Name = ShardName.Name;

        // A Project loads what an earlier event stored, e.g. the koepelgegevens for a new lidmaatschap. With a bigger
        // batch, that document is not in the query yet.
        Options.BatchSize = 1;
        Options.EnableDocumentTrackingByIdentity = true;
        Options.DeleteViewTypeOnTeardown<KoepelrelatieDocument>();
        Options.DeleteViewTypeOnTeardown<KoepelgegevensDocument>();
    }

    public void Project(IEvent<FeitelijkeVerenigingWerdGeregistreerd> @event, IDocumentOperations ops) =>
        ops.Store(NieuweKoepelgegevens(@event, @event.Data.Naam));

    public void Project(
        IEvent<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> @event,
        IDocumentOperations ops
    ) => ops.Store(NieuweKoepelgegevens(@event, @event.Data.Naam));

    public void Project(IEvent<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd> @event, IDocumentOperations ops) =>
        ops.Store(NieuweKoepelgegevens(@event, @event.Data.Naam));

    public Task Project(IEvent<NaamWerdGewijzigd> @event, IDocumentOperations ops) =>
        WijzigNaam(@event, @event.Data.Naam, ops);

    public Task Project(IEvent<NaamWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        WijzigNaam(@event, @event.Data.Naam, ops);

    public Task Project(IEvent<VerenigingWerdGeidentificeerdAlsKoepel> @event, IDocumentOperations ops) =>
        WijzigKoepelgegevens(@event, ops, x => x.Koepelstatus = Koepelstatus.Koepel.Value);

    public Task Project(IEvent<VerenigingWerdGeidentificeerdAlsGeenKoepel> @event, IDocumentOperations ops) =>
        WijzigKoepelgegevens(@event, ops, x => x.Koepelstatus = Koepelstatus.GeenKoepel.Value);

    public Task Project(IEvent<KoepelstatusWerdTerugGezetNaarNietBepaald> @event, IDocumentOperations ops) =>
        WijzigKoepelgegevens(@event, ops, x => x.Koepelstatus = Koepelstatus.NietBepaald.Value);

    public Task Project(IEvent<KoepelstatusWerdTerugGezetNaarOnbekend> @event, IDocumentOperations ops) =>
        WijzigKoepelgegevens(@event, ops, x => x.Koepelstatus = Koepelstatus.Onbekend.Value);

    public Task Project(IEvent<KoepelPrivacyverklaringWerdGeaccepteerd> @event, IDocumentOperations ops) =>
        WijzigKoepelgegevens(@event, ops, x => x.PrivacyVerklaringGeaccepteerd = true);

    public Task Project(IEvent<KoepelPrivacyverklaringWerdIngetrokken> @event, IDocumentOperations ops) =>
        WijzigKoepelgegevens(@event, ops, x => x.PrivacyVerklaringGeaccepteerd = false);

    // The verenigingsstatus follows the detail (BeheerVerenigingDetailProjector).
    public Task Project(IEvent<VerenigingWerdGestopt> @event, IDocumentOperations ops) =>
        WijzigVerenigingsstatus(@event, VerenigingStatus.Gestopt, ops);

    public Task Project(IEvent<VerenigingWerdGestoptInKBO> @event, IDocumentOperations ops) =>
        WijzigVerenigingsstatus(@event, VerenigingStatus.Gestopt, ops);

    public Task Project(IEvent<KBOStatusWerdGecorrigeerdNaarActief> @event, IDocumentOperations ops) =>
        WijzigVerenigingsstatus(@event, VerenigingStatus.Actief, ops);

    public Task Project(IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> @event, IDocumentOperations ops) =>
        WijzigVerenigingsstatus(@event, VerenigingStatus.Dubbel, ops);

    public Task Project(IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> @event, IDocumentOperations ops) =>
        WijzigVerenigingsstatus(@event, @event.Data.VorigeStatus, ops);

    public Task Project(IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> @event, IDocumentOperations ops) =>
        WijzigVerenigingsstatus(@event, @event.Data.VorigeStatus, ops);

    public Task Project(IEvent<LidmaatschapWerdToegevoegd> @event, IDocumentOperations ops) =>
        BewaarLidmaatschappen(@event.StreamKey!, [@event.Data.Lidmaatschap], ops);

    public Task Project(IEvent<LidmaatschapWerdGewijzigd> @event, IDocumentOperations ops) =>
        BewaarLidmaatschappen(@event.StreamKey!, [@event.Data.Lidmaatschap], ops);

    // The nightly job activates and expires the lidmaatschappen.
    public Task Project(IEvent<LidmaatschapWerdGeactiveerd> @event, IDocumentOperations ops) =>
        WijzigActief(@event.StreamKey!, @event.Data.LidmaatschapId, actief: true, ops);

    public Task Project(IEvent<LidmaatschapWerdVerlopen> @event, IDocumentOperations ops) =>
        WijzigActief(@event.StreamKey!, @event.Data.LidmaatschapId, actief: false, ops);

    public void Project(IEvent<LidmaatschapWerdVerwijderd> @event, IDocumentOperations ops) =>
        ops.Delete<KoepelrelatieDocument>(
            KoepelrelatieDocument.LidmaatschapId(@event.StreamKey!, @event.Data.Lidmaatschap.LidmaatschapId)
        );

    public Task Project(IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event, IDocumentOperations ops) =>
        BewaarSubvereniging(@event.StreamKey!, @event.Data.SubverenigingVan.AndereVereniging, ops);

    public Task Project(IEvent<SubverenigingRelatieWerdGewijzigd> @event, IDocumentOperations ops) =>
        BewaarSubvereniging(@event.StreamKey!, @event.Data.AndereVereniging, ops);

    public void Project(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> @event,
        IDocumentOperations ops
    ) => ops.Delete<KoepelrelatieDocument>(KoepelrelatieDocument.SubverenigingId(@event.StreamKey!));

    public void Project(IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> @event, IDocumentOperations ops) =>
        ops.Delete<KoepelrelatieDocument>(KoepelrelatieDocument.SubverenigingId(@event.StreamKey!));

#pragma warning disable CS0618
    /// <summary>
    ///     The overgenomen and verruimde lidmaatschappen, and the overgenomen subvereniging-relatie, become relaties of
    ///     the authentieke vereniging. The relaties of the dubbele vereniging stay; its status Dubbel hides them.
    /// </summary>
    public async Task Project(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        IDocumentOperations ops
    )
    {
        var vCode = @event.StreamKey!;

        await BewaarLidmaatschappen(
            vCode,
            @event.Data.OvergenomenGegevens.Lidmaatschappen.Select(x => x.NieuweWaarde).ToArray(),
            ops
        );

        if (@event.Data.OvergenomenGegevens.SubverenigingVan is { } subverenigingVan)
            await BewaarSubvereniging(vCode, subverenigingVan.NieuweWaarde.AndereVereniging, ops);
    }
#pragma warning restore CS0618

    // Relaties where this vereniging is the koepel stay: the lid keeps its lidmaatschap, like in the domain. They
    // cannot be reached without the koepelgegevens of the koepel.
    public void Project(IEvent<VerenigingWerdVerwijderd> @event, IDocumentOperations ops) =>
        Verwijder(@event.StreamKey!, ops);

    public void Project(IEvent<Archived> @event, IDocumentOperations ops) => Verwijder(@event.StreamKey!, ops);

    private static KoepelgegevensDocument NieuweKoepelgegevens(IEvent @event, string naam) =>
        new()
        {
            VCode = @event.StreamKey!,
            Naam = naam,
            Metadata = new Metadata(@event.Sequence, @event.Version),
        };

    private static async Task WijzigKoepelgegevens(
        IEvent @event,
        IDocumentOperations ops,
        Action<KoepelgegevensDocument> wijzig
    )
    {
        var koepelgegevens = await ops.LoadAsync<KoepelgegevensDocument>(@event.StreamKey!);

        if (koepelgegevens is null)
            return;

        wijzig(koepelgegevens);
        koepelgegevens.Metadata = new Metadata(@event.Sequence, @event.Version);
        ops.Store(koepelgegevens);
    }

    private static async Task WijzigNaam(IEvent @event, string naam, IDocumentOperations ops)
    {
        await WijzigKoepelgegevens(@event, ops, x => x.Naam = naam);
        await WijzigRelaties(@event.StreamKey!, ops, relatie => relatie.Naam = naam);
    }

    private static async Task WijzigVerenigingsstatus(IEvent @event, string status, IDocumentOperations ops)
    {
        await WijzigKoepelgegevens(@event, ops, x => x.Status = status);
        await WijzigRelaties(@event.StreamKey!, ops, relatie => relatie.Verenigingsstatus = status);
    }

    /// <summary>The relaties where this vereniging is the lid or the subvereniging: a few, not those of a koepel.</summary>
    private static async Task WijzigRelaties(
        string vCode,
        IDocumentOperations ops,
        Action<KoepelrelatieDocument> wijzig
    )
    {
        var relaties = await ops.Query<KoepelrelatieDocument>().Where(x => x.VCode == vCode).ToListAsync();

        foreach (var relatie in relaties)
        {
            wijzig(relatie);
            ops.Store(relatie);
        }
    }

    private static async Task WijzigActief(string vCode, int lidmaatschapId, bool actief, IDocumentOperations ops)
    {
        var relatie = await ops.LoadAsync<KoepelrelatieDocument>(
            KoepelrelatieDocument.LidmaatschapId(vCode, lidmaatschapId)
        );

        if (relatie is null)
            return;

        relatie.Actief = actief;
        ops.Store(relatie);
    }

    private static async Task BewaarLidmaatschappen(
        string vCode,
        Registratiedata.Lidmaatschap[] lidmaatschappen,
        IDocumentOperations ops
    )
    {
        if (lidmaatschappen.Length == 0)
            return;

        var vereniging = await ops.LoadAsync<KoepelgegevensDocument>(vCode);

        foreach (var lidmaatschap in lidmaatschappen)
        {
            ops.Store(
                new KoepelrelatieDocument
                {
                    Id = KoepelrelatieDocument.LidmaatschapId(vCode, lidmaatschap.LidmaatschapId),
                    KoepelVCode = lidmaatschap.AndereVereniging,
                    VCode = vCode,
                    Relatietype = RelatieType.Lidmaatschap.Value,
                    Naam = vereniging?.Naam ?? string.Empty,
                    Actief = lidmaatschap.Status == LidmaatschapStatus.Labels.Actief,
                    Van = lidmaatschap.DatumVan,
                    Tot = lidmaatschap.DatumTot,
                    Verenigingsstatus = vereniging?.Status ?? VerenigingStatus.Actief,
                }
            );
        }
    }

    private static async Task BewaarSubvereniging(string vCode, string koepelVCode, IDocumentOperations ops)
    {
        var vereniging = await ops.LoadAsync<KoepelgegevensDocument>(vCode);

        ops.Store(
            new KoepelrelatieDocument
            {
                Id = KoepelrelatieDocument.SubverenigingId(vCode),
                KoepelVCode = koepelVCode,
                VCode = vCode,
                Relatietype = RelatieType.Subvereniging.Value,
                Naam = vereniging?.Naam ?? string.Empty,
                Actief = true,
                Verenigingsstatus = vereniging?.Status ?? VerenigingStatus.Actief,
            }
        );
    }

    private static void Verwijder(string vCode, IDocumentOperations ops)
    {
        ops.Delete<KoepelgegevensDocument>(vCode);
        ops.DeleteWhere<KoepelrelatieDocument>(x => x.VCode == vCode);
    }
}
