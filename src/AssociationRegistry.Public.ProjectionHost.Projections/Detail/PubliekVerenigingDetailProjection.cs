namespace AssociationRegistry.Public.ProjectionHost.Projections.Detail;

using Events;
using Extensions;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten;
using Marten.Events.Projections;
using Schema.Detail;

public partial class PubliekVerenigingDetailProjection : EventProjection
{
    public static readonly ShardName ShardName = new("publiek.postgres.detail");

    public PubliekVerenigingDetailProjection()
    {
        Name = ShardName.Name;
        // Needs a batch size of 1, because otherwise if Registered and NameChanged arrive in 1 batch/slice,
        // the newly persisted document from xxxWerdGeregistreerd is not in the
        // Query yet when we handle NaamWerdGewijzigd.
        // see also https://martendb.io/events/projections/event-projections.html#reusing-documents-in-the-same-batch

        Options.BatchSize = 1;
        Options.EnableDocumentTrackingByIdentity = true;

        Options.DeleteViewTypeOnTeardown<PubliekVerenigingDetailDocument>();
    }

    public PubliekVerenigingDetailDocument Create(
        IEvent<FeitelijkeVerenigingWerdGeregistreerd> @event,
        IDocumentOperations ops
    ) => DoCreate(@event, ops, PubliekVerenigingDetailProjector.Create);

    public PubliekVerenigingDetailDocument Create(
        IEvent<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> @event,
        IDocumentOperations ops
    ) => DoCreate(@event, ops, PubliekVerenigingDetailProjector.Create);

    public PubliekVerenigingDetailDocument Create(
        IEvent<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd> @event,
        IDocumentOperations ops
    ) => DoCreate(@event, ops, PubliekVerenigingDetailProjector.Create);

    public void Project(IEvent<Archived> @event, IDocumentOperations ops) =>
        ops.Delete<PubliekVerenigingDetailDocument>(@event.StreamKey!);

    public async Task Project(IEvent<NaamWerdGewijzigd> @event, IDocumentOperations ops)
    {
        var updateDocs = Enumerable.Empty<PubliekVerenigingDetailDocument>().ToList();
        var vereniging = (await ops.LoadAsync<PubliekVerenigingDetailDocument>(@event.StreamKey!))!;

        var gerelateerdeVerenigingen = await ops.Query<PubliekVerenigingDetailDocument>()
            .Where(d => d.Relaties.Any(r => r.AndereVereniging.VCode == vereniging.VCode))
            .ToListAsync();

        foreach (var gerelateerdeVereniging in gerelateerdeVerenigingen)
        {
            gerelateerdeVereniging.Relaties = gerelateerdeVereniging
                .Relaties.UpdateSingle(
                    identityFunc: relatie => relatie.AndereVereniging.VCode == @event.Data.VCode,
                    update: r =>
                    {
                        r.AndereVereniging.Naam = @event.Data.Naam;

                        return r;
                    }
                )
                .ToArray();

            PubliekVerenigingDetailProjector.UpdateMetadata(@event, gerelateerdeVereniging);
            updateDocs.Add(gerelateerdeVereniging);
        }

        PubliekVerenigingDetailProjector.Apply(@event, vereniging);
        PubliekVerenigingDetailProjector.UpdateMetadata(@event, vereniging);

        updateDocs.Add(vereniging);
        ops.StoreObjects(updateDocs);
    }

    public async Task Project(IEvent<RoepnaamWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KorteNaamWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KorteBeschrijvingWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<StartdatumWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<StartdatumWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<DoelgroepWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LocatieWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LocatieWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LocatieWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<HoofdactiviteitenVerenigingsloketWerdenGewijzigd> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenNietBepaald> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenBepaald> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenNietVanToepassing> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingWerdUitgeschrevenUitPubliekeDatastroom> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdIngeschrevenInPubliekeDatastroom> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelWerdOvergenomenUitKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelWerdVerwijderdUitKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelVolgensKBOWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdOvergenomenUitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenUitKBOWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdGestopt> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdGestoptInKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KBOStatusWerdGecorrigeerdNaarActief> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public void Project(IEvent<VerenigingWerdVerwijderd> @event, IDocumentOperations ops) =>
        ops.Delete<PubliekVerenigingDetailDocument>(@event.StreamKey);

    public async Task Project(IEvent<NaamWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KorteNaamWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdVerwijderdUitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<RechtsvormWerdGewijzigdInKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdOvergenomenUitAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdGewijzigdInAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdNietGevondenInAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresNietUniekInAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdOntkoppeldVanAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LocatieDuplicaatWerdVerwijderdNaAdresMatch> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdGeactiveerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdVerlopen> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

#pragma warning disable CS0618
    public async Task Project(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);
#pragma warning restore CS0618

    public async Task Project(IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<SubverenigingRelatieWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<SubverenigingDetailsWerdenGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGeregistreerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGeschorst> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<SchorsingVanErkenningWerdOpgeheven> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningRedenVanSchorsingWerdGecorrigeerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGeactiveerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdVerlopen> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdInStopzettingGeplaatst> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdUitStopzettingGehaald> @event, IDocumentOperations ops) =>
        await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, PubliekVerenigingDetailProjector.Apply);

    private static async Task Update<T>(
        IEvent<T> @event,
        IDocumentOperations ops,
        Action<IEvent<T>, PubliekVerenigingDetailDocument> action
    )
        where T : notnull => await Update(@event.StreamKey!, @event, ops, action);

    private static async Task Update<T>(
        string vCode,
        IEvent<T> @event,
        IDocumentOperations ops,
        Action<IEvent<T>, PubliekVerenigingDetailDocument> action
    )
        where T : notnull
    {
        var doc = (await ops.LoadAsync<PubliekVerenigingDetailDocument>(vCode))!;

        action(@event, doc);
        PubliekVerenigingDetailProjector.UpdateMetadata(@event, doc);

        ops.Store(doc);
    }

    private static PubliekVerenigingDetailDocument DoCreate<T>(
        IEvent<T> @event,
        IDocumentOperations ops,
        Func<IEvent<T>, PubliekVerenigingDetailDocument> action
    )
        where T : notnull
    {
        var doc = action(@event);
        PubliekVerenigingDetailProjector.UpdateMetadata(@event, doc);
        ops.Insert(doc);

        return doc;
    }
}
