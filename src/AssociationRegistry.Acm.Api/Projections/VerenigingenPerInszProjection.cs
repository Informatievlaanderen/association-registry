namespace AssociationRegistry.Acm.Api.Projections;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Events;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten;
using Marten.Events.Projections;
using Schema.VerenigingenPerInsz;

public partial class VerenigingenPerInszProjection : EventProjection
{
    public static readonly ShardName ShardName = new("acm.postgres.verenigingenperinsz");

    public VerenigingenPerInszProjection()
    {
        Name = ShardName.Name;
        // Needs a batch size of 1, because otherwise if Registered and NameChanged arrive in 1 batch/slice,
        // the newly persisted VerenigingenPerInszDocument from FeitelijkeVerenigingWerdGeregistreerd is not in the
        // Query yet when we handle NaamWerdGewijzigd
        Options.BatchSize = 1;
        Options.MaximumHopperSize = 1;
        Options.DeleteViewTypeOnTeardown<VerenigingenPerInszDocument>();
    }

    public async Task Project(FeitelijkeVerenigingWerdGeregistreerd werdGeregistreerd, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(VerenigingDocumentProjector.Apply(werdGeregistreerd));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(werdGeregistreerd, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd werdGeregistreerd,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.Add(VerenigingDocumentProjector.Apply(werdGeregistreerd));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(werdGeregistreerd, ops));

        ops.StoreObjects(docs);
    }

    public void Project(VerenigingMetRechtspersoonlijkheidWerdGeregistreerd werdGeregistreerd, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(VerenigingDocumentProjector.Apply(werdGeregistreerd));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        IEvent<RechtsvormWerdGewijzigdInKBO> rechtsvormWerdGewijzigdInKbo,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(rechtsvormWerdGewijzigdInKbo, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(rechtsvormWerdGewijzigdInKbo, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(NaamWerdGewijzigd naamWerdGewijzigd, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(naamWerdGewijzigd, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(naamWerdGewijzigd, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(IEvent<NaamWerdGewijzigdInKbo> naamWerdGewijzigdInKbo, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(naamWerdGewijzigdInKbo, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(naamWerdGewijzigdInKbo, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        IEvent<VertegenwoordigerWerdToegevoegd> vertegenwoordigerWerdToegevoegd,
        IDocumentOperations ops
    ) => ops.Store(await VerenigingenPerInszProjector.Apply(vertegenwoordigerWerdToegevoegd, ops));

    public async Task Project(
        IEvent<VertegenwoordigerWerdVerwijderd> vertegenwoordigerWerdVerwijderd,
        IDocumentOperations ops
    ) => StoreOrDelete(await VerenigingenPerInszProjector.Apply(vertegenwoordigerWerdVerwijderd, ops), ops);

    public async Task Project(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsNietGekend> vertegenwoordigerWerdVerwijderd,
        IDocumentOperations ops
    ) => StoreOrDelete(await VerenigingenPerInszProjector.Apply(vertegenwoordigerWerdVerwijderd, ops), ops);

    public async Task Project(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden> vertegenwoordigerWerdVerwijderd,
        IDocumentOperations ops
    ) => StoreOrDelete(await VerenigingenPerInszProjector.Apply(vertegenwoordigerWerdVerwijderd, ops), ops);

    public async Task Project(
        IEvent<VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd> @event,
        IDocumentOperations ops
    )
    {
        foreach (var doc in await VerenigingenPerInszProjector.Apply(@event, ops))
            StoreOrDelete(doc, ops);
    }

    // A document without verenigingen only holds the insz (its id): delete it. The query answers the same without it.
    private static void StoreOrDelete(VerenigingenPerInszDocument doc, IDocumentOperations ops)
    {
        if (doc.Verenigingen.Count == 0)
            ops.Delete<VerenigingenPerInszDocument>(doc.Insz);
        else
            ops.Store(doc);
    }

    public async Task Project(
        IEvent<VertegenwoordigerWerdOvergenomenUitKBO> vertegenwoordigerWerdOvergenomenUitKbo,
        IDocumentOperations ops
    ) => ops.Store(await VerenigingenPerInszProjector.Apply(vertegenwoordigerWerdOvergenomenUitKbo, ops));

    public async Task Project(IEvent<VertegenwoordigerWerdToegevoegdVanuitKBO> @event, IDocumentOperations ops) =>
        ops.Store(await VerenigingenPerInszProjector.Apply(@event, ops));

    public async Task Project(IEvent<VertegenwoordigerWerdVerwijderdUitKBO> @event, IDocumentOperations ops) =>
        StoreOrDelete(await VerenigingenPerInszProjector.Apply(@event, ops), ops);

    public async Task Project(IEvent<VerenigingWerdGestopt> verenigingWerdGestopt, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(verenigingWerdGestopt, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(verenigingWerdGestopt, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(IEvent<VerenigingWerdVerwijderd> verenigingWerdVerwijderd, IDocumentOperations ops)
    {
        ops.Store(await VerenigingDocumentProjector.Apply(verenigingWerdVerwijderd, ops));

        foreach (var doc in await VerenigingenPerInszProjector.Apply(verenigingWerdVerwijderd, ops))
            StoreOrDelete(doc, ops);
    }

    public async Task Project(IEvent<Archived> archived, IDocumentOperations ops)
    {
        var streamKey = archived.StreamKey!;

        var documents = await ops.GetVerenigingenPerInszDocuments(streamKey);

        foreach (var doc in documents)
        {
            doc.Verenigingen = doc.Verenigingen.Where(v => v.VCode != streamKey).ToList();

            if (doc.Verenigingen.Count == 0)
                ops.Delete<VerenigingenPerInszDocument>(doc.Insz);
            else
                ops.Store(doc);
        }
    }

    public async Task Project(
        IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> verenigingWerdGemarkeerdAlsDubbelVan,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.AddRange(await VerenigingenPerInszProjector.Apply(verenigingWerdGemarkeerdAlsDubbelVan, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        IEvent<VerenigingAanvaarddeDubbeleVereniging> verenigingAanvaarddeDubbeleVereniging,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(verenigingAanvaarddeDubbeleVereniging, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(verenigingAanvaarddeDubbeleVereniging, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> @event,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.AddRange(await VerenigingenPerInszProjector.Apply(@event, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> markeringDubbeleVerengingWerdGecorrigeerd,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.AddRange(await VerenigingenPerInszProjector.Apply(markeringDubbeleVerengingWerdGecorrigeerd, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(IEvent<VerenigingAanvaarddeCorrectieDubbeleVereniging> @event, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(@event, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(@event, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        IEvent<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> @event,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(@event, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(@event, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> @event,
        IDocumentOperations ops
    )
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(@event, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(@event, ops));

        ops.StoreObjects(docs);
    }

    public async Task Project(IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> @event, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(@event, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(@event, ops));

        ops.StoreObjects(docs);
    }

#pragma warning disable CS0618
    public async Task Project(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        IDocumentOperations ops
    )
    {
        var vereniging = await VerenigingDocumentProjector.Apply(@event, ops);

        var docs = new List<object> { vereniging };
        docs.AddRange(await VerenigingenPerInszProjector.Apply(@event, vereniging, ops));

        ops.StoreObjects(docs);
    }
#pragma warning restore CS0618

    public async Task Project(IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event, IDocumentOperations ops)
    {
        var docs = new List<object>();

        docs.Add(await VerenigingDocumentProjector.Apply(@event, ops));
        docs.AddRange(await VerenigingenPerInszProjector.Apply(@event, ops));

        ops.StoreObjects(docs);
    }
}
