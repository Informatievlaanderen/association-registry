namespace AssociationRegistry.Public.ProjectionHost.Projections.Sequence;

using Events;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten.Events.Aggregation;
using Schema.Sequence;

public partial class PubliekVerenigingSequenceProjection
    : SingleStreamProjection<PubliekVerenigingSequenceDocument, string>
{
    public static readonly ShardName ShardName = new("publiek.postgres.sequence");

    public PubliekVerenigingSequenceProjection()
    {
        Name = ShardName.Name;
        Options.DeleteViewTypeOnTeardown<PubliekVerenigingSequenceDocument>();
        DeleteEvent<Archived>();
    }

    public PubliekVerenigingSequenceDocument Create(IEvent<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd> e) =>
        new()
        {
            Sequence = e.Sequence,
            VCode = e.Data.VCode,
            Version = (int)e.Version,
        };

    public PubliekVerenigingSequenceDocument Create(IEvent<FeitelijkeVerenigingWerdGeregistreerd> e) =>
        new()
        {
            Sequence = e.Sequence,
            VCode = e.Data.VCode,
            Version = (int)e.Version,
        };

    public PubliekVerenigingSequenceDocument Create(
        IEvent<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> e
    ) =>
        new()
        {
            Sequence = e.Sequence,
            VCode = e.Data.VCode,
            Version = (int)e.Version,
        };

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AdresHeeftGeenVerschillenMetAdressenregister> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenKonNietOvergenomenWordenUitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<GeotagsWerdenBepaald> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<MaatschappelijkeZetelKonNietOvergenomenWordenUitKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<SynchronisatieMetKboWasSuccesvol> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdIngeschrevenOpWijzigingenUitKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdVerwijderd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<NaamWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KorteNaamWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KorteBeschrijvingWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<StartdatumWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<StartdatumWerdGewijzigdInKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<DoelgroepWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenWerdToegevoegd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenWerdVerwijderd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<HoofdactiviteitenVerenigingsloketWerdenGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<WerkingsgebiedenWerdenNietBepaald> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<WerkingsgebiedenWerdenBepaald> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<WerkingsgebiedenWerdenGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<WerkingsgebiedenWerdenNietVanToepassing> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerWerdToegevoegd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerWerdVerwijderd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsNietGekend> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdUitgeschrevenUitPubliekeDatastroom> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdIngeschrevenInPubliekeDatastroom> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LocatieWerdToegevoegd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LocatieWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LocatieWerdVerwijderd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<MaatschappelijkeZetelWerdOvergenomenUitKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<MaatschappelijkeZetelVolgensKBOWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenWerdOvergenomenUitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<RoepnaamWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdGestopt> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<EinddatumWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerWerdOvergenomenUitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerWerdToegevoegdVanuitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerWerdGewijzigdInKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerWerdVerwijderdUitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenUitKBOWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<NaamWerdGewijzigdInKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KorteNaamWerdGewijzigdInKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenWerdGewijzigdInKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenWerdVerwijderdUitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ContactgegevenWerdInBeheerGenomenDoorKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<MaatschappelijkeZetelWerdGewijzigdInKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<MaatschappelijkeZetelWerdVerwijderdUitKbo> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<RechtsvormWerdGewijzigdInKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdGestoptInKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KBOStatusWerdGecorrigeerdNaarActief> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AdresWerdOvergenomenUitAdressenregister> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AdresWerdNietGevondenInAdressenregister> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AdresNietUniekInAdressenregister> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AdresKonNietOvergenomenWordenUitAdressenregister> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AdresWerdGewijzigdInAdressenregister> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AdresWerdOntkoppeldVanAdressenregister> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LocatieDuplicaatWerdVerwijderdNaAdresMatch> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LidmaatschapWerdToegevoegd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LidmaatschapWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LidmaatschapWerdGeactiveerd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LidmaatschapWerdVerlopen> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<LidmaatschapWerdVerwijderd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingAanvaarddeDubbeleVereniging> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

#pragma warning disable CS0618
    public PubliekVerenigingSequenceDocument Apply(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);
#pragma warning restore CS0618

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingAanvaarddeCorrectieDubbeleVereniging> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KszSyncHeeftVertegenwoordigerBevestigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<BankrekeningnummerWerdToegevoegd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<BankrekeningnummerWerdToegevoegdVanuitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<BankrekeningnummerWerdVerwijderdUitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<BankrekeningnummerWerdVerwijderd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<BankrekeningnummerWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AanwezigheidBankrekeningnummerValidatieDocumentWerdBevestigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<AanwezigheidBankrekeningnummerValidatieDocumentWerdOngedaanGemaakt> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<SubverenigingRelatieWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<SubverenigingDetailsWerdenGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<BankrekeningnummerWerdOvergenomenVanuitKBO> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ErkenningWerdGeregistreerd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ErkenningWerdGeschorst> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<SchorsingVanErkenningWerdOpgeheven> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ErkenningRedenVanSchorsingWerdGecorrigeerd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ErkenningWerdGewijzigd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ErkenningWerdVerwijderd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ErkenningWerdGeactiveerd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<ErkenningWerdVerlopen> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdErkend> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdNietLangerErkend> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdInStopzettingGeplaatst> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdUitStopzettingGehaald> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdGeidentificeerdAlsKoepel> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdGeidentificeerdAlsGeenKoepel> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KoepelstatusWerdTerugGezetNaarNietBepaald> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KoepelstatusWerdTerugGezetNaarOnbekend> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KoepelPrivacyverklaringWerdGeaccepteerd> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<KoepelPrivacyverklaringWerdIngetrokken> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    public PubliekVerenigingSequenceDocument Apply(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel> e,
        PubliekVerenigingSequenceDocument doc
    ) => UpdateVersion(e, doc);

    private static PubliekVerenigingSequenceDocument UpdateVersion<T>(
        IEvent<T> e,
        PubliekVerenigingSequenceDocument doc
    )
    {
        doc.Version = (int)e.Version;
        doc.Sequence = (int)e.Sequence;

        return doc;
    }
}
