namespace AssociationRegistry.Admin.ProjectionHost.Projections.Detail;

using Events;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten;
using Marten.Events.Projections;
using Marten.Linq.SoftDeletes;
using Schema.Detail;

public partial class BeheerVerenigingDetailProjection : EventProjection
{
    public static readonly ShardName ShardName = new("beheer.postgres.detail");

    public BeheerVerenigingDetailProjection()
    {
        Name = ShardName.Name;

        // Needs a batch size of 1, because otherwise if Registered and NameChanged arrive in 1 batch/slice,
        // the newly persisted document from xxxWerdGeregistreerd is not in the
        // Query yet when we handle NaamWerdGewijzigd.
        // see also https://martendb.io/events/projections/event-projections.html#reusing-documents-in-the-same-batch

        Options.BatchSize = 1;
        Options.EnableDocumentTrackingByIdentity = true;
        Options.DeleteViewTypeOnTeardown<BeheerVerenigingDetailDocument>();
    }

    public BeheerVerenigingDetailDocument Create(
        IEvent<FeitelijkeVerenigingWerdGeregistreerd> @event,
        IDocumentOperations ops
    ) => DoCreate(@event, ops, BeheerVerenigingDetailProjector.Create);

    public BeheerVerenigingDetailDocument Create(
        IEvent<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> @event,
        IDocumentOperations ops
    ) => DoCreate(@event, ops, BeheerVerenigingDetailProjector.Create);

    public BeheerVerenigingDetailDocument Create(
        IEvent<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd> @event,
        IDocumentOperations ops
    ) => DoCreate(@event, ops, BeheerVerenigingDetailProjector.Create);

    public async Task Project(IEvent<NaamWerdGewijzigd> @event, IDocumentOperations ops)
    {
        var updateDocs = Enumerable.Empty<BeheerVerenigingDetailDocument>().ToList();
        var vereniging = (await ops.LoadAsync<BeheerVerenigingDetailDocument>(@event.StreamKey!))!;

        var gerelateerdeVerenigingen = await ops.Query<BeheerVerenigingDetailDocument>()
            .Where(d => d.Relaties.Any(r => r.AndereVereniging.VCode == vereniging.VCode))
            .ToListAsync();

        foreach (var gerelateerdeVereniging in gerelateerdeVerenigingen)
        {
            gerelateerdeVereniging.Relaties = gerelateerdeVereniging
                .Relaties.UpdateSingleWith(
                    identityFunc: relatie => relatie.AndereVereniging.VCode == @event.Data.VCode,
                    update: r => r with { AndereVereniging = r.AndereVereniging with { Naam = @event.Data.Naam } }
                )
                .ToArray();

            BeheerVerenigingDetailProjector.UpdateMetadata(@event, gerelateerdeVereniging);
            updateDocs.Add(gerelateerdeVereniging);
        }

        BeheerVerenigingDetailProjector.Apply(@event, vereniging);
        BeheerVerenigingDetailProjector.UpdateMetadata(@event, vereniging);
        updateDocs.Add(vereniging);
        ops.StoreObjects(updateDocs);
    }

    public async Task Project(IEvent<KorteNaamWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KorteBeschrijvingWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<StartdatumWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<StartdatumWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<DoelgroepWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<HoofdactiviteitenVerenigingsloketWerdenGewijzigd> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenNietBepaald> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenBepaald> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<WerkingsgebiedenWerdenNietVanToepassing> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VertegenwoordigerWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VertegenwoordigerWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VertegenwoordigerWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsNietGekend> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingWerdUitgeschrevenUitPubliekeDatastroom> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdIngeschrevenInPubliekeDatastroom> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LocatieWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LocatieWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LocatieWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelWerdOvergenomenUitKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelVolgensKBOWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdOvergenomenUitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<RoepnaamWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdGestopt> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<EinddatumWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VertegenwoordigerWerdOvergenomenUitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VertegenwoordigerWerdVerwijderdUitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VertegenwoordigerWerdToegevoegdVanuitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VertegenwoordigerWerdGewijzigdInKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenUitKBOWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdVerwijderd> @event, IDocumentOperations ops) =>
        await SoftDelete(@event.StreamKey, ops);

    public void Project(IEvent<Archived> @event, IDocumentOperations ops) =>
        ops.Delete<BeheerVerenigingDetailDocument>(@event.StreamKey!);

    public async Task Project(IEvent<NaamWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KorteNaamWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdVerwijderdUitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ContactgegevenWerdInBeheerGenomenDoorKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelWerdGewijzigdInKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MaatschappelijkeZetelWerdVerwijderdUitKbo> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<RechtsvormWerdGewijzigdInKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdGestoptInKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KBOStatusWerdGecorrigeerdNaarActief> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdOvergenomenUitAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdNietGevondenInAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresNietUniekInAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<AdresKonNietOvergenomenWordenUitAdressenregister> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdGewijzigdInAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresWerdOntkoppeldVanAdressenregister> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<SynchronisatieMetKboWasSuccesvol> @event, IDocumentOperations ops) =>
        await UpdateMetadataOnly(@event, ops);

    public async Task Project(IEvent<ContactgegevenKonNietOvergenomenWordenUitKBO> @event, IDocumentOperations ops) =>
        await UpdateMetadataOnly(@event, ops);

    public async Task Project(
        IEvent<MaatschappelijkeZetelKonNietOvergenomenWordenUitKbo> @event,
        IDocumentOperations ops
    ) => await UpdateMetadataOnly(@event, ops);

    public async Task Project(IEvent<VerenigingWerdIngeschrevenOpWijzigingenUitKbo> @event, IDocumentOperations ops) =>
        await UpdateMetadataOnly(@event, ops);

    public async Task Project(IEvent<LocatieDuplicaatWerdVerwijderdNaAdresMatch> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<AdresHeeftGeenVerschillenMetAdressenregister> @event, IDocumentOperations ops) =>
        await UpdateMetadataOnly(@event, ops);

    public async Task Project(IEvent<LidmaatschapWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdGeactiveerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdVerlopen> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<LidmaatschapWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingAanvaarddeDubbeleVereniging> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingAanvaarddeCorrectieDubbeleVereniging> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<SubverenigingRelatieWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<SubverenigingDetailsWerdenGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<BankrekeningnummerWerdToegevoegd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<BankrekeningnummerWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<AanwezigheidBankrekeningnummerValidatieDocumentWerdBevestigd> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<AanwezigheidBankrekeningnummerValidatieDocumentWerdOngedaanGemaakt> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<BankrekeningnummerWerdToegevoegdVanuitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<BankrekeningnummerWerdVerwijderdUitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<BankrekeningnummerWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<BankrekeningnummerWerdOvergenomenVanuitKBO> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGeregistreerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGeschorst> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGeactiveerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdVerlopen> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<SchorsingVanErkenningWerdOpgeheven> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningRedenVanSchorsingWerdGecorrigeerd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdGewijzigd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<ErkenningWerdVerwijderd> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

#pragma warning disable CS0618
    public async Task Project(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);
#pragma warning restore CS0618

    public async Task Project(IEvent<VerenigingWerdInStopzettingGeplaatst> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdUitStopzettingGehaald> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel> @event,
        IDocumentOperations ops
    ) => await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdGeidentificeerdAlsKoepel> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<VerenigingWerdGeidentificeerdAlsGeenKoepel> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KoepelstatusWerdTerugGezetNaarNietBepaald> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<KoepelstatusWerdTerugGezetNaarOnbekend> @event, IDocumentOperations ops) =>
        await Update(@event, ops, BeheerVerenigingDetailProjector.Apply);

    public async Task Project(IEvent<GeotagsWerdenBepaald> @event, IDocumentOperations ops) =>
        await UpdateMetadataOnly(@event, ops);

    public async Task Project(IEvent<KszSyncHeeftVertegenwoordigerBevestigd> @event, IDocumentOperations ops) =>
        await UpdateMetadataOnly(@event, ops);

    // Also for a verwijderde vereniging (MaybeDeleted): its document is soft deleted, but it still holds the
    // persoonsgegevens until their bewaartermijn expires. Storing it undeletes it, so it is deleted again.
    public async Task Project(
        IEvent<VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd> @event,
        IDocumentOperations ops
    )
    {
        var doc = await ops.Query<BeheerVerenigingDetailDocument>()
            .Where(d => d.MaybeDeleted() && d.VCode == @event.StreamKey)
            .SingleAsync();
        var verwijderd = doc.Deleted;

        BeheerVerenigingDetailProjector.Apply(@event, doc);
        BeheerVerenigingDetailProjector.UpdateMetadata(@event, doc);

        ops.Store(doc);

        if (verwijderd)
            await SoftDelete(doc.VCode, ops);
    }

    private async Task SoftDelete(string? streamKey, IDocumentOperations ops) =>
        ops.Delete<BeheerVerenigingDetailDocument>(streamKey);

    private static async Task Update<T>(
        IEvent<T> @event,
        IDocumentOperations ops,
        Action<IEvent<T>, BeheerVerenigingDetailDocument> action
    )
        where T : notnull => await Update(@event.StreamKey!, @event, ops, action);

    private static async Task Update<T>(
        string vCode,
        IEvent<T> @event,
        IDocumentOperations ops,
        Action<IEvent<T>, BeheerVerenigingDetailDocument> action
    )
        where T : notnull
    {
        var doc = (await ops.LoadAsync<BeheerVerenigingDetailDocument>(vCode))!;

        action(@event, doc);
        BeheerVerenigingDetailProjector.UpdateMetadata(@event, doc);

        ops.Store(doc);
    }

    private static async Task UpdateMetadataOnly<T>(IEvent<T> @event, IDocumentOperations ops)
        where T : notnull
    {
        var doc = (await ops.LoadAsync<BeheerVerenigingDetailDocument>(@event.StreamKey))!;

        BeheerVerenigingDetailProjector.UpdateMetadata(@event, doc);

        ops.Store(doc);
    }

    private static BeheerVerenigingDetailDocument DoCreate<T>(
        IEvent<T> @event,
        IDocumentOperations ops,
        Func<IEvent<T>, BeheerVerenigingDetailDocument> action
    )
        where T : notnull
    {
        var doc = action(@event);
        BeheerVerenigingDetailProjector.UpdateMetadata(@event, doc);
        ops.Insert(doc);

        return doc;
    }
}
