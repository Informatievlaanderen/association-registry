namespace AssociationRegistry.DecentraalBeheer.Vereniging;

using Adressen;
using AssociationRegistry.Vereniging.Bronnen;
using Bankrekeningen;
using Emails;
using Erkenningen;
using Events;
using Exceptions;
using Framework;
using Geotags;
using JasperFx;
using Koepels;
using Marten.Schema;
using SocialMedias;
using Subtypes.Default;
using Subtypes.FeitelijkeVereniging;
using Subtypes.NietBepaald;
using Subtypes.NoSubtype;
using Subtypes.Subvereniging;
using TelefoonNummers;

public record VerenigingState : IHasVersion
{
    [Identity]
    public string Identity
    {
        get => VCode;
        set => VCode = VCode.Create(value);
    }

    public Verenigingstype Verenigingstype { get; init; } = null!;
    public IVerenigingssubtype Verenigingssubtype { get; init; }
    public VCode VCode { get; private set; } = null!;
    public KboNummer? KboNummer { get; private init; }
    public VerenigingsNaam Naam { get; private init; } = null!;
    public string? Roepnaam { get; private init; }
    public string? KorteNaam { get; private init; }
    public string? KorteBeschrijving { get; private init; }
    public Datum? Startdatum { get; private init; }
    public Datum? Einddatum { get; private init; }
    public Doelgroep? Doelgroep { get; private init; }
    public bool IsUitgeschrevenUitPubliekeDatastroom { get; private init; }
    public Contactgegevens Contactgegevens { get; private init; } = Contactgegevens.Empty;
    public Vertegenwoordigers Vertegenwoordigers { get; private init; } = Vertegenwoordigers.Empty;
    public Locaties Locaties { get; init; } = Locaties.Empty;
    public Lidmaatschappen Lidmaatschappen { get; init; } = Lidmaatschappen.Empty;

    /// <summary>De verenigingen waarbij deze vereniging een lidmaatschap heeft.</summary>
    public VCode[] VerenigingenVanLidmaatschappen =>
        Lidmaatschappen.Select(x => x.AndereVereniging).Distinct().ToArray();

    public HoofdactiviteitenVerenigingsloket HoofdactiviteitenVerenigingsloket { get; private init; } =
        HoofdactiviteitenVerenigingsloket.Empty;

    public Werkingsgebieden Werkingsgebieden { get; private init; } = Werkingsgebieden.NietBepaald;
    public bool GeotagsGeinitialiseerd { get; set; }
    public bool IsGestopt => VerenigingStatus == VerenigingStatus.Gestopt;
    public bool IsIngeschrevenOpWijzigingenUitKbo { get; private init; }
    public List<string> HandledIdempotenceKeys { get; set; } = new();
    public bool IsErkend { get; set; }
    public bool InStopzetting { get; set; }
    public Koepelgegevens Koepelgegevens { get; init; } = Koepelgegevens.Default;

    /// <summary>
    ///     The vereniging from vr-namens on whose behalf this vereniging was registered; null when a beheerder registered
    ///     it, or when it was registered before vr-namens was stored.
    /// </summary>
    public VCode? GeregistreerdNamens { get; private init; }

    public bool IsVerwijderd { get; set; }
    public bool IsAuthentiekeVereniging => CorresponderendeVCodes.Length != 0;
    public string[] CorresponderendeVCodes { get; set; } = [];
    public VerenigingStatus VerenigingStatus { get; set; }
    public GeotagsCollection Geotags { get; set; } = GeotagsCollection.Null;
    public Bankrekeningnummers Bankrekeningnummers { get; init; } = Bankrekeningnummers.Empty;

    public Erkenningen.Erkenningen Erkenningen { get; init; } =
        DecentraalBeheer.Vereniging.Erkenningen.Erkenningen.Empty;

    public long Version { get; set; }

    public VerenigingState Apply(FeitelijkeVerenigingWerdGeregistreerd @event) =>
        new()
        {
            Verenigingstype = Verenigingstype.FeitelijkeVereniging,
            VCode = VCode.Hydrate(@event.VCode),
            Naam = VerenigingsNaam.Hydrate(@event.Naam),
            KorteNaam = @event.KorteNaam,
            KorteBeschrijving = @event.KorteBeschrijving,
            Startdatum = Datum.Hydrate(@event.Startdatum),
            Doelgroep = Doelgroep.Hydrate(@event.Doelgroep.Minimumleeftijd, @event.Doelgroep.Maximumleeftijd),
            IsUitgeschrevenUitPubliekeDatastroom = @event.IsUitgeschrevenUitPubliekeDatastroom,
            Contactgegevens = @event.Contactgegevens.Aggregate(
                Contactgegevens.Empty,
                func: (lijst, c) =>
                    Contactgegevens.Hydrate(
                        lijst.Append(
                            Contactgegeven.Hydrate(
                                c.ContactgegevenId,
                                Contactgegeventype.Parse(c.Contactgegeventype),
                                c.Waarde,
                                c.Beschrijving,
                                c.IsPrimair,
                                Bron.Initiator
                            )
                        )
                    )
            ),
            Vertegenwoordigers = @event.Vertegenwoordigers.Aggregate(
                Vertegenwoordigers.Empty,
                func: (lijst, v) =>
                    Vertegenwoordigers.Hydrate(
                        lijst.Append(
                            Vertegenwoordiger.Hydrate(
                                v.VertegenwoordigerId,
                                Insz.Hydrate(v.Insz),
                                v.Rol,
                                v.Roepnaam,
                                Voornaam.Hydrate(v.Voornaam),
                                Achternaam.Hydrate(v.Achternaam),
                                v.IsPrimair,
                                Email.Hydrate(v.Email),
                                TelefoonNummer.Hydrate(v.Telefoon),
                                TelefoonNummer.Hydrate(v.Mobiel),
                                SocialMedia.Hydrate(v.SocialMedia)
                            )
                        )
                    )
            ),
            Locaties = @event.Locaties.Aggregate(
                Locaties.Empty,
                func: (lijst, l) =>
                    Locaties.Hydrate(
                        lijst.Append(
                            Locatie.Hydrate(
                                l.LocatieId,
                                l.Naam,
                                l.IsPrimair,
                                l.Locatietype,
                                l.Adres is null
                                    ? null
                                    : Adres.Hydrate(
                                        l.Adres.Straatnaam,
                                        l.Adres.Huisnummer,
                                        l.Adres.Busnummer,
                                        l.Adres.Postcode,
                                        l.Adres.Gemeente,
                                        l.Adres.Land
                                    ),
                                l.AdresId is null
                                    ? null
                                    : AdresId.Hydrate(Adresbron.Parse(l.AdresId.Broncode), l.AdresId.Bronwaarde)
                            )
                        )
                    )
            ),
            HoofdactiviteitenVerenigingsloket = HoofdactiviteitenVerenigingsloket.Hydrate(
                @event
                    .HoofdactiviteitenVerenigingsloket.Select(h => HoofdactiviteitVerenigingsloket.Create(h.Code))
                    .ToArray()
            ),
            Werkingsgebieden = Werkingsgebieden.NietBepaald,
            VerenigingStatus = new VerenigingStatus.StatusActief(),
        };

    public VerenigingState Apply(VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd @event) =>
        new()
        {
            Verenigingstype = Verenigingstype.VZER,
            Verenigingssubtype = new DefaultSubtype(),
            VCode = VCode.Hydrate(@event.VCode),
            Naam = VerenigingsNaam.Hydrate(@event.Naam),
            KorteNaam = @event.KorteNaam,
            KorteBeschrijving = @event.KorteBeschrijving,
            Startdatum = Datum.Hydrate(@event.Startdatum),
            Doelgroep = Doelgroep.Hydrate(@event.Doelgroep.Minimumleeftijd, @event.Doelgroep.Maximumleeftijd),
            IsUitgeschrevenUitPubliekeDatastroom = @event.IsUitgeschrevenUitPubliekeDatastroom,
            Contactgegevens = @event.Contactgegevens.Aggregate(
                Contactgegevens.Empty,
                func: (lijst, c) =>
                    Contactgegevens.Hydrate(
                        lijst.Append(
                            Contactgegeven.Hydrate(
                                c.ContactgegevenId,
                                Contactgegeventype.Parse(c.Contactgegeventype),
                                c.Waarde,
                                c.Beschrijving,
                                c.IsPrimair,
                                Bron.Initiator
                            )
                        )
                    )
            ),
            Vertegenwoordigers = @event.Vertegenwoordigers.Aggregate(
                Vertegenwoordigers.Empty,
                func: (lijst, v) =>
                    Vertegenwoordigers.Hydrate(
                        lijst.Append(
                            Vertegenwoordiger.Hydrate(
                                v.VertegenwoordigerId,
                                Insz.Hydrate(v.Insz),
                                v.Rol,
                                v.Roepnaam,
                                Voornaam.Hydrate(v.Voornaam),
                                Achternaam.Hydrate(v.Achternaam),
                                v.IsPrimair,
                                Email.Hydrate(v.Email),
                                TelefoonNummer.Hydrate(v.Telefoon),
                                TelefoonNummer.Hydrate(v.Mobiel),
                                SocialMedia.Hydrate(v.SocialMedia)
                            )
                        )
                    )
            ),
            Locaties = @event.Locaties.Aggregate(
                Locaties.Empty,
                func: (lijst, l) =>
                    Locaties.Hydrate(
                        lijst.Append(
                            Locatie.Hydrate(
                                l.LocatieId,
                                l.Naam,
                                l.IsPrimair,
                                l.Locatietype,
                                l.Adres is null
                                    ? null
                                    : Adres.Hydrate(
                                        l.Adres.Straatnaam,
                                        l.Adres.Huisnummer,
                                        l.Adres.Busnummer,
                                        l.Adres.Postcode,
                                        l.Adres.Gemeente,
                                        l.Adres.Land
                                    ),
                                l.AdresId is null
                                    ? null
                                    : AdresId.Hydrate(Adresbron.Parse(l.AdresId.Broncode), l.AdresId.Bronwaarde)
                            )
                        )
                    )
            ),
            HoofdactiviteitenVerenigingsloket = HoofdactiviteitenVerenigingsloket.Hydrate(
                @event
                    .HoofdactiviteitenVerenigingsloket.Select(h => HoofdactiviteitVerenigingsloket.Create(h.Code))
                    .ToArray()
            ),
            Bankrekeningnummers = @event.Bankrekeningnummers.Aggregate(
                Bankrekeningnummers.Empty,
                func: (lijst, b) =>
                    Bankrekeningnummers.Hydrate(
                        lijst.Append(
                            Bankrekeningnummer.Hydrate(
                                b.BankrekeningnummerId,
                                b.Iban,
                                b.Doel,
                                b.Titularissen,
                                Bron.Initiator,
                                []
                            )
                        )
                    )
            ),
            Werkingsgebieden = Werkingsgebieden.NietBepaald,
            VerenigingStatus = new VerenigingStatus.StatusActief(),
            GeregistreerdNamens = string.IsNullOrEmpty(@event.GeregistreerdNamens)
                ? null
                : VCode.Hydrate(@event.GeregistreerdNamens),
        };

    public VerenigingState Apply(VerenigingMetRechtspersoonlijkheidWerdGeregistreerd @event) =>
        new()
        {
            Verenigingstype = Verenigingstype.Parse(@event.Rechtsvorm),
            Verenigingssubtype = new NoSubtype(),
            VCode = VCode.Hydrate(@event.VCode),
            KboNummer = KboNummer.Hydrate(@event.KboNummer),
            Naam = VerenigingsNaam.Hydrate(@event.Naam),
            KorteNaam = @event.KorteNaam,
            Startdatum = Datum.Hydrate(@event.Startdatum),
            VerenigingStatus = new VerenigingStatus.StatusActief(),
        };

    public VerenigingState Apply(VerenigingWerdIngeschrevenOpWijzigingenUitKbo _) =>
        this with
        {
            IsIngeschrevenOpWijzigingenUitKbo = true,
        };

    public VerenigingState Apply(NaamWerdGewijzigd @event) => this with { Naam = VerenigingsNaam.Hydrate(@event.Naam) };

    public VerenigingState Apply(KorteNaamWerdGewijzigd @event) => this with { KorteNaam = @event.KorteNaam };

    public VerenigingState Apply(KorteBeschrijvingWerdGewijzigd @event) =>
        this with
        {
            KorteBeschrijving = @event.KorteBeschrijving,
        };

    public VerenigingState Apply(StartdatumWerdGewijzigd @event) =>
        this with
        {
            Startdatum = Datum.Hydrate(@event.Startdatum),
        };

    public VerenigingState Apply(VerenigingWerdGestopt @event) =>
        this with
        {
            Einddatum = Datum.Hydrate(@event.Einddatum),
            VerenigingStatus = new VerenigingStatus.StatusGestopt(),
        };

    public VerenigingState Apply(VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt _) =>
        this with
        {
            InStopzetting = false,
        };

    public VerenigingState Apply(VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel _) =>
        this with
        {
            InStopzetting = false,
        };

    public VerenigingState Apply(VerenigingWerdGestoptInKBO @event) =>
        this with
        {
            Einddatum = Datum.Hydrate(@event.Einddatum),
            VerenigingStatus = new VerenigingStatus.StatusGestopt(),
        };

    public VerenigingState Apply(VerenigingWerdVerwijderd @event) => this with { IsVerwijderd = true };

    public VerenigingState Apply(EinddatumWerdGewijzigd @event) =>
        this with
        {
            Einddatum = Datum.Hydrate(@event.Einddatum),
        };

    public VerenigingState Apply(DoelgroepWerdGewijzigd @event) =>
        this with
        {
            Doelgroep = Doelgroep.Hydrate(@event.Doelgroep.Minimumleeftijd, @event.Doelgroep.Maximumleeftijd),
        };

    public VerenigingState Apply(ContactgegevenWerdToegevoegd @event) =>
        this with
        {
            Contactgegevens = Contactgegevens.Hydrate(
                Contactgegevens.Append(
                    Contactgegeven.Hydrate(
                        @event.ContactgegevenId,
                        Contactgegeventype.Parse(@event.Contactgegeventype),
                        @event.Waarde,
                        @event.Beschrijving,
                        @event.IsPrimair,
                        Bron.Initiator
                    )
                )
            ),
        };

    public VerenigingState Apply(ContactgegevenWerdVerwijderd @event) =>
        this with
        {
            Contactgegevens = Contactgegevens.Hydrate(Contactgegevens.Without(@event.ContactgegevenId)),
        };

    public VerenigingState Apply(ContactgegevenWerdGewijzigd @event) =>
        this with
        {
            Contactgegevens = Contactgegevens.Hydrate(
                Contactgegevens
                    .Without(@event.ContactgegevenId)
                    .Append(
                        Contactgegeven.Hydrate(
                            @event.ContactgegevenId,
                            Contactgegeventype.Parse(@event.Contactgegeventype),
                            @event.Waarde,
                            @event.Beschrijving,
                            @event.IsPrimair,
                            Bron.Initiator
                        )
                    )
            ),
        };

    public VerenigingState Apply(ContactgegevenUitKBOWerdGewijzigd @event)
    {
        var contactgegeven = Contactgegevens.Single(c => c.ContactgegevenId == @event.ContactgegevenId);

        return this with
        {
            Contactgegevens = Contactgegevens.Hydrate(
                Contactgegevens
                    .Without(@event.ContactgegevenId)
                    .Append(contactgegeven with { Beschrijving = @event.Beschrijving, IsPrimair = @event.IsPrimair })
            ),
        };
    }

    public VerenigingState Apply(KBOStatusWerdGecorrigeerdNaarActief _) =>
        this with
        {
            VerenigingStatus = VerenigingStatus.Actief,
            Einddatum = null,
        };

    public VerenigingState Apply(HoofdactiviteitenVerenigingsloketWerdenGewijzigd @event) =>
        this with
        {
            HoofdactiviteitenVerenigingsloket = HoofdactiviteitenVerenigingsloket.Hydrate(
                @event
                    .HoofdactiviteitenVerenigingsloket.Select(h => HoofdactiviteitVerenigingsloket.Create(h.Code))
                    .ToArray()
            ),
        };

    public VerenigingState Apply(WerkingsgebiedenWerdenGewijzigd @event) =>
        this with
        {
            Werkingsgebieden = Werkingsgebieden.Hydrate(
                @event.Werkingsgebieden.Select(h => Werkingsgebied.Hydrate(h.Code, h.Naam)).ToArray()
            ),
        };

    public VerenigingState Apply(WerkingsgebiedenWerdenBepaald @event) =>
        this with
        {
            Werkingsgebieden = Werkingsgebieden.Hydrate(
                @event.Werkingsgebieden.Select(h => Werkingsgebied.Hydrate(h.Code, h.Naam)).ToArray()
            ),
        };

    public VerenigingState Apply(WerkingsgebiedenWerdenNietBepaald _) =>
        this with
        {
            Werkingsgebieden = Werkingsgebieden.NietBepaald,
        };

    public VerenigingState Apply(WerkingsgebiedenWerdenNietVanToepassing _) =>
        this with
        {
            Werkingsgebieden = Werkingsgebieden.NietVanToepassing,
        };

    public VerenigingState Apply(VertegenwoordigerWerdToegevoegd @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(
                Vertegenwoordigers.Append(
                    Vertegenwoordiger.Hydrate(
                        @event.VertegenwoordigerId,
                        Insz.Hydrate(@event.Insz),
                        @event.Rol,
                        @event.Roepnaam,
                        Voornaam.Hydrate(@event.Voornaam),
                        Achternaam.Hydrate(@event.Achternaam),
                        @event.IsPrimair,
                        Email.Hydrate(@event.Email),
                        TelefoonNummer.Hydrate(@event.Telefoon),
                        TelefoonNummer.Hydrate(@event.Mobiel),
                        SocialMedia.Hydrate(@event.SocialMedia)
                    )
                )
            ),
        };

    public VerenigingState Apply(VertegenwoordigerWerdGewijzigd @event)
    {
        var vertegenwoordiger = Vertegenwoordigers[@event.VertegenwoordigerId];

        return this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(
                Vertegenwoordigers
                    .Without(@event.VertegenwoordigerId)
                    .Append(
                        Vertegenwoordiger.Hydrate(
                            @event.VertegenwoordigerId,
                            Insz.Hydrate(vertegenwoordiger.Insz),
                            @event.Rol,
                            @event.Roepnaam,
                            Voornaam.Hydrate(@event.Voornaam),
                            Achternaam.Hydrate(@event.Achternaam),
                            @event.IsPrimair,
                            Email.Hydrate(@event.Email),
                            TelefoonNummer.Hydrate(@event.Telefoon),
                            TelefoonNummer.Hydrate(@event.Mobiel),
                            SocialMedia.Hydrate(@event.SocialMedia),
                            vertegenwoordiger.BevestigdDoorKsz
                        )
                    )
            ),
        };
    }

    public VerenigingState Apply(VertegenwoordigerWerdVerwijderd @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(Vertegenwoordigers.Without(@event.VertegenwoordigerId)),
        };

    public VerenigingState Apply(VerenigingWerdUitgeschrevenUitPubliekeDatastroom @event) =>
        this with
        {
            IsUitgeschrevenUitPubliekeDatastroom = true,
        };

    public VerenigingState Apply(VerenigingWerdIngeschrevenInPubliekeDatastroom @event) =>
        this with
        {
            IsUitgeschrevenUitPubliekeDatastroom = false,
        };

    public VerenigingState Apply(LocatieWerdToegevoegd @event) =>
        this with
        {
            Locaties = Locaties.Hydrate(Locaties.AppendFromEventData(@event.Locatie)),
        };

    public VerenigingState Apply(LidmaatschapWerdToegevoegd @event) =>
        this with
        {
            Lidmaatschappen = Lidmaatschappen.Hydrate(Lidmaatschappen.AppendFromEventData(@event.Lidmaatschap)),
        };

    public VerenigingState Apply(LidmaatschapWerdGewijzigd @event) =>
        this with
        {
            Lidmaatschappen = Lidmaatschappen.Hydrate(
                Lidmaatschappen.Without(@event.Lidmaatschap.LidmaatschapId).AppendFromEventData(@event.Lidmaatschap)
            ),
        };

    public VerenigingState Apply(LidmaatschapWerdGeactiveerd @event) =>
        MetLidmaatschapStatus(@event.LidmaatschapId, LidmaatschapStatus.Actief);

    public VerenigingState Apply(LidmaatschapWerdVerlopen @event) =>
        MetLidmaatschapStatus(@event.LidmaatschapId, LidmaatschapStatus.Verlopen);

    private VerenigingState MetLidmaatschapStatus(int lidmaatschapId, LidmaatschapStatus status)
    {
        var lidmaatschap = Lidmaatschappen.SingleOrDefault(x => x.LidmaatschapId == lidmaatschapId);

        if (lidmaatschap is null)
            return this;

        return this with
        {
            Lidmaatschappen = Lidmaatschappen.Hydrate(
                Lidmaatschappen.Without(lidmaatschapId).Append(lidmaatschap with { Status = status })
            ),
        };
    }

    public VerenigingState Apply(LidmaatschapWerdVerwijderd @event) =>
        this with
        {
            Lidmaatschappen = Lidmaatschappen.Hydrate(Lidmaatschappen.Without(@event.Lidmaatschap.LidmaatschapId)),
        };

    public VerenigingState Apply(LocatieWerdGewijzigd @event) =>
        this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.Locatie.LocatieId).AppendFromEventData(@event.Locatie)),
        };

    public VerenigingState Apply(MaatschappelijkeZetelVolgensKBOWerdGewijzigd @event)
    {
        var maatschappelijkeZetel = Locaties[@event.LocatieId];

        return this with
        {
            Locaties = Locaties.Hydrate(
                Locaties
                    .Without(@event.LocatieId)
                    .Append(maatschappelijkeZetel with { Naam = @event.Naam, IsPrimair = @event.IsPrimair })
            ),
        };
    }

    public VerenigingState Apply(LocatieWerdVerwijderd @event) =>
        this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.Locatie.LocatieId)),
        };

    public VerenigingState Apply(MaatschappelijkeZetelWerdOvergenomenUitKbo @event) =>
        this with
        {
            Locaties = Locaties.Hydrate(Locaties.AppendFromEventData(@event.Locatie)),
        };

    public VerenigingState Apply(MaatschappelijkeZetelWerdGewijzigdInKbo @event) =>
        this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.Locatie.LocatieId).AppendFromEventData(@event.Locatie)),
        };

    public VerenigingState Apply(MaatschappelijkeZetelWerdVerwijderdUitKbo @event) =>
        this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.Locatie.LocatieId)),
        };

    public VerenigingState Apply(VertegenwoordigerWerdOvergenomenUitKBO @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(Vertegenwoordigers.AppendFromEventData(@event)),
        };

    public VerenigingState Apply(ContactgegevenWerdOvergenomenUitKBO @event) =>
        this with
        {
            Contactgegevens = Contactgegevens.Hydrate(
                Contactgegevens.Append(
                    Contactgegeven.Hydrate(
                        @event.ContactgegevenId,
                        Contactgegeventype.Parse(@event.Contactgegeventype),
                        @event.Waarde,
                        string.Empty,
                        isPrimair: false,
                        Bron.KBO,
                        ContactgegeventypeVolgensKbo.Parse(@event.TypeVolgensKbo)
                    )
                )
            ),
        };

    public VerenigingState Apply(ContactgegevenWerdGewijzigdInKbo @event) =>
        this with
        {
            Contactgegevens = Contactgegevens.Hydrate(
                Contactgegevens
                    .Without(@event.ContactgegevenId)
                    .Append(
                        Contactgegeven.Hydrate(
                            @event.ContactgegevenId,
                            Contactgegeventype.Parse(@event.Contactgegeventype),
                            @event.Waarde,
                            string.Empty,
                            isPrimair: false,
                            Bron.KBO,
                            ContactgegeventypeVolgensKbo.Parse(@event.TypeVolgensKbo)
                        )
                    )
            ),
        };

    public VerenigingState Apply(ContactgegevenKonNietOvergenomenWordenUitKBO @event) => this;

    public VerenigingState Apply(MaatschappelijkeZetelKonNietOvergenomenWordenUitKbo @event) => this;

    public VerenigingState Apply(RoepnaamWerdGewijzigd @event) => this with { Roepnaam = @event.Roepnaam };

    public VerenigingState Apply(SynchronisatieMetKboWasSuccesvol @event) => this;

    public VerenigingState Apply(NaamWerdGewijzigdInKbo @event) =>
        this with
        {
            Naam = VerenigingsNaam.Hydrate(@event.Naam),
        };

    public VerenigingState Apply(RechtsvormWerdGewijzigdInKBO @event) =>
        this with
        {
            Verenigingstype = Verenigingstype.Parse(@event.Rechtsvorm),
        };

    public VerenigingState Apply(KorteNaamWerdGewijzigdInKbo @event) => this with { KorteNaam = @event.KorteNaam };

    public VerenigingState Apply(StartdatumWerdGewijzigdInKbo @event) =>
        this with
        {
            Startdatum = Datum.Hydrate(@event.Startdatum),
        };

    public VerenigingState Apply(ContactgegevenWerdVerwijderdUitKBO @event) =>
        this with
        {
            Contactgegevens = Contactgegevens.Hydrate(Contactgegevens.Without(@event.ContactgegevenId)),
        };

    public VerenigingState Apply(ContactgegevenWerdInBeheerGenomenDoorKbo @event)
    {
        var contactgegeven = Contactgegevens.Single(c => c.ContactgegevenId == @event.ContactgegevenId);

        return this with
        {
            Contactgegevens = Contactgegevens.Hydrate(
                Contactgegevens.Without(@event.ContactgegevenId).Append(contactgegeven with { Bron = Bron.KBO })
            ),
        };
    }

    public VerenigingState Apply(AdresWerdOvergenomenUitAdressenregister @event)
    {
        var locatie = Locaties.SingleOrDefault(x => x.LocatieId == @event.LocatieId);

        if (locatie is null)
            return this;

        return this with
        {
            Locaties = Locaties.Hydrate(
                Locaties
                    .Without(@event.LocatieId)
                    .Append(
                        locatie with
                        {
                            AdresId = AdresId.Hydrate(@event.AdresId.Broncode, @event.AdresId.Bronwaarde),
                            Adres = Adres.Hydrate(@event.Adres),
                        }
                    )
            ),
        };
    }

    public VerenigingState Apply(AdresWerdNietGevondenInAdressenregister @event)
    {
        var locatie = Locaties.SingleOrDefault(x => x.LocatieId == @event.LocatieId);

        if (locatie is null)
            return this;

        return this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.LocatieId).Append(locatie with { AdresId = null })),
        };
    }

    public VerenigingState Apply(AdresKonNietOvergenomenWordenUitAdressenregister @event)
    {
        var locatie = Locaties.SingleOrDefault(x => x.LocatieId == @event.LocatieId);

        if (locatie is null)
            return this;

        return this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.LocatieId).Append(locatie with { AdresId = null })),
        };
    }

    public VerenigingState Apply(AdresNietUniekInAdressenregister @event)
    {
        var locatie = Locaties.SingleOrDefault(x => x.LocatieId == @event.LocatieId);

        if (locatie is null)
            return this;

        return this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.LocatieId).Append(locatie with { AdresId = null })),
        };
    }

    public VerenigingState Apply(AdresWerdGewijzigdInAdressenregister @event)
    {
        if (!HandledIdempotenceKeys.Contains(@event.IdempotenceKey))
            HandledIdempotenceKeys.Add(@event.IdempotenceKey);

        var locatie = Locaties.SingleOrDefault(x => x.LocatieId == @event.LocatieId);

        if (locatie is null)
            return this;

        return this with
        {
            Locaties = Locaties.Hydrate(
                Locaties
                    .Without(@event.LocatieId)
                    .Append(
                        locatie with
                        {
                            AdresId = AdresId.Hydrate(@event.AdresId.Broncode, @event.AdresId.Bronwaarde),
                            Adres = Adres.Hydrate(@event.Adres),
                        }
                    )
            ),
        };
    }

    public VerenigingState Apply(AdresWerdOntkoppeldVanAdressenregister @event)
    {
        var locatie = Locaties.SingleOrDefault(x => x.LocatieId == @event.LocatieId);

        if (locatie is null)
            return this;

        return this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.LocatieId).Append(locatie with { AdresId = null })),
        };
    }

    public VerenigingState Apply(LocatieDuplicaatWerdVerwijderdNaAdresMatch @event)
    {
        var locatie = Locaties.SingleOrDefault(x => x.LocatieId == @event.VerwijderdeLocatieId);

        if (locatie is null)
            return this;

        return this with
        {
            Locaties = Locaties.Hydrate(Locaties.Without(@event.VerwijderdeLocatieId)),
        };
    }

    public VerenigingState Apply(AdresHeeftGeenVerschillenMetAdressenregister @event) => this;

    public VerenigingState Apply(VerenigingWerdGemarkeerdAlsDubbelVan @event) =>
        this with
        {
            VerenigingStatus = new VerenigingStatus.StatusDubbel(
                VCode.Hydrate(@event.VCodeAuthentiekeVereniging),
                VerenigingStatus
            ),
        };

    public VerenigingState Apply(VerenigingAanvaarddeDubbeleVereniging @event) =>
        this with
        {
            CorresponderendeVCodes = CorresponderendeVCodes.Append(@event.VCodeDubbeleVereniging).ToArray(),
        };

    /// <summary>
    ///     Voorlopig worden de basisgegevens, hoofdactiviteiten, werkingsgebieden, contactgegevens, locaties, vertegenwoordigers, bankrekeningnummers, erkenningen en lidmaatschappen samengevoegd; de
    ///     subvereniging is nog leeg.
    ///     Een samengevoegd lidmaatschap vervangt het bestaande met hetzelfde id.
    /// </summary>
#pragma warning disable CS0618
    public VerenigingState Apply(DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging @event)
    {
        var basisgegevens = @event.OvergenomenGegevens.Basisgegevens;

        var addedWerkingsgebieden = @event
            .OvergenomenGegevens.Werkingsgebieden.Select(x =>
                Werkingsgebied.Hydrate(x.NieuweWaarde.Code, x.NieuweWaarde.Naam)
            )
            .ToArray();

        return this with
        {
            HoofdactiviteitenVerenigingsloket = HoofdactiviteitenVerenigingsloket.Hydrate(
                HoofdactiviteitenVerenigingsloket
                    .Concat(
                        @event.OvergenomenGegevens.Hoofdactiviteiten.Select(x =>
                            HoofdactiviteitVerenigingsloket.Create(x.NieuweWaarde.Code)
                        )
                    )
                    .ToArray()
            ),
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen.Concat(
                    @event.OvergenomenGegevens.Erkenningen.Select(x =>
                        Erkenning.Hydrate(
                            x.NieuweWaarde.ErkenningId,
                            x.NieuweWaarde.GeregistreerdDoor,
                            x.NieuweWaarde.IpdcProduct,
                            x.NieuweWaarde.Startdatum,
                            x.NieuweWaarde.Einddatum,
                            x.NieuweWaarde.Hernieuwingsdatum,
                            x.NieuweWaarde.HernieuwingsUrl,
                            x.NieuweWaarde.RedenSchorsing,
                            x.NieuweWaarde.Status
                        )
                    )
                )
            ),
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(
                Bankrekeningnummers.Concat(
                    @event.OvergenomenGegevens.Bankrekeningnummers.Select(x =>
                        Bankrekeningnummer.Hydrate(
                            x.NieuweWaarde.BankrekeningnummerId,
                            x.NieuweWaarde.Iban,
                            x.NieuweWaarde.Doel,
                            x.NieuweWaarde.Titularissen,
                            Bron.Initiator,
                            x.NieuweWaarde.BevestigdDoor.Select(b => new GegevensInitiator
                                {
                                    OvoCode = b.OvoCode,
                                    Naam = b.Naam,
                                })
                                .ToArray()
                        )
                    )
                )
            ),
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(
                Vertegenwoordigers.Concat(
                    @event.OvergenomenGegevens.Vertegenwoordigers.Select(x =>
                        Vertegenwoordiger.Hydrate(
                            x.NieuweWaarde.VertegenwoordigerId,
                            Insz.Hydrate(x.NieuweWaarde.Insz),
                            x.NieuweWaarde.Rol,
                            x.NieuweWaarde.Roepnaam,
                            Voornaam.Hydrate(x.NieuweWaarde.Voornaam),
                            Achternaam.Hydrate(x.NieuweWaarde.Achternaam),
                            x.NieuweWaarde.IsPrimair,
                            Email.Hydrate(x.NieuweWaarde.Email),
                            TelefoonNummer.Hydrate(x.NieuweWaarde.Telefoon),
                            TelefoonNummer.Hydrate(x.NieuweWaarde.Mobiel),
                            SocialMedia.Hydrate(x.NieuweWaarde.SocialMedia)
                        )
                    )
                )
            ),
            Locaties = Locaties.Hydrate(
                @event.OvergenomenGegevens.Locaties.Aggregate(
                    (IEnumerable<Locatie>)Locaties,
                    (locaties, x) => locaties.AppendFromEventData(x.NieuweWaarde)
                )
            ),
            Lidmaatschappen = Lidmaatschappen.Hydrate(
                @event.OvergenomenGegevens.Lidmaatschappen.Aggregate(
                    (IEnumerable<Lidmaatschap>)Lidmaatschappen,
                    (lidmaatschappen, x) =>
                        lidmaatschappen.Without(x.NieuweWaarde.LidmaatschapId).AppendFromEventData(x.NieuweWaarde)
                )
            ),
            Contactgegevens = Contactgegevens.Hydrate(
                Contactgegevens.Concat(
                    @event.OvergenomenGegevens.Contactgegevens.Select(x =>
                        Contactgegeven.Hydrate(
                            x.NieuweWaarde.ContactgegevenId,
                            Contactgegeventype.Parse(x.NieuweWaarde.Contactgegeventype),
                            x.NieuweWaarde.Waarde,
                            x.NieuweWaarde.Beschrijving,
                            x.NieuweWaarde.IsPrimair,
                            Bron.Initiator
                        )
                    )
                )
            ),
            Werkingsgebieden = addedWerkingsgebieden.Contains(Werkingsgebied.NietVanToepassing)
                ? Werkingsgebieden.NietVanToepassing
                : Werkingsgebieden.Hydrate(Werkingsgebieden.Concat(addedWerkingsgebieden).ToArray()),
            KorteNaam = basisgegevens.KorteNaam?.NieuweWaarde ?? KorteNaam,
            KorteBeschrijving = basisgegevens.KorteBeschrijving?.NieuweWaarde ?? KorteBeschrijving,
            Startdatum = basisgegevens.Startdatum is null
                ? Startdatum
                : Datum.Hydrate(basisgegevens.Startdatum.NieuweWaarde),
            Doelgroep = basisgegevens.Doelgroep is null
                ? Doelgroep
                : Doelgroep.Hydrate(
                    basisgegevens.Doelgroep.NieuweWaarde.Minimumleeftijd,
                    basisgegevens.Doelgroep.NieuweWaarde.Maximumleeftijd
                ),
        };
    }
#pragma warning restore CS0618

    public VerenigingState Apply(VerenigingAanvaarddeCorrectieDubbeleVereniging @event) =>
        this with
        {
            CorresponderendeVCodes = CorresponderendeVCodes.Where(x => x != @event.VCodeDubbeleVereniging).ToArray(),
        };

    public VerenigingState Apply(WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt @event) =>
        this with
        {
            VerenigingStatus = VerenigingStatus.ParseVorigeStatus(@event.VorigeStatus),
        };

    public VerenigingState Apply(MarkeringDubbeleVerengingWerdGecorrigeerd @event) =>
        this with
        {
            VerenigingStatus = VerenigingStatus.ParseVorigeStatus(@event.VorigeStatus),
        };

    public VerenigingState Apply(
        FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid @event
    ) => this with { Verenigingstype = Verenigingstype.VZER, Verenigingssubtype = new DefaultSubtype() };

    public VerenigingState Apply(VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging @event) =>
        this with
        {
            Verenigingssubtype = new FeitelijkeVerenigingSubtype(),
        };

    public VerenigingState Apply(VerenigingssubtypeWerdTerugGezetNaarNietBepaald @event) =>
        this with
        {
            Verenigingssubtype = new NietBepaaldSubtype(),
        };

    public VerenigingState Apply(VerenigingssubtypeWerdVerfijndNaarSubvereniging @event) =>
        this with
        {
            Verenigingssubtype = new SubverenigingSubtype(SubverenigingVan.Hydrate(@event)),
        };

    public VerenigingState Apply(SubverenigingRelatieWerdGewijzigd @event) =>
        this with
        {
            Verenigingssubtype = Verenigingssubtype.Apply(@event),
        };

    public VerenigingState Apply(SubverenigingDetailsWerdenGewijzigd @event) =>
        this with
        {
            Verenigingssubtype = Verenigingssubtype.Apply(@event),
        };

    public VerenigingState Apply(GeotagsWerdenBepaald @event) =>
        this with
        {
            GeotagsGeinitialiseerd = true,
            Geotags = GeotagsCollection.Hydrate(@event.Geotags),
        };

    public VerenigingState Apply(VertegenwoordigerWerdToegevoegdVanuitKBO @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(Vertegenwoordigers.AppendFromEventData(@event)),
        };

    public VerenigingState Apply(VertegenwoordigerWerdGewijzigdInKBO @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(
                Vertegenwoordigers.Without(@event.VertegenwoordigerId).AppendFromEventData(@event)
            ),
        };

    public VerenigingState Apply(VertegenwoordigerWerdVerwijderdUitKBO @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(Vertegenwoordigers.Without(@event.VertegenwoordigerId)),
        };

    public VerenigingState Apply(KszSyncHeeftVertegenwoordigerAangeduidAlsNietGekend @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(Vertegenwoordigers.Without(@event.VertegenwoordigerId)),
        };

    public VerenigingState Apply(KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden @event) =>
        this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(Vertegenwoordigers.Without(@event.VertegenwoordigerId)),
        };

    public VerenigingState Apply(BankrekeningnummerWerdToegevoegd @event) =>
        this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(Bankrekeningnummers.AppendFromEventData(@event)),
        };

    public VerenigingState Apply(ErkenningWerdGeregistreerd @event) =>
        this with
        {
            Erkenningen = Erkenningen.Hydrate(Erkenningen.AppendFromEventData(@event)),
        };

    public VerenigingState Apply(VerenigingWerdErkend _) => this with { IsErkend = true };

    public VerenigingState Apply(VerenigingWerdInStopzettingGeplaatst _) => this with { InStopzetting = true };

    public VerenigingState Apply(VerenigingWerdUitStopzettingGehaald _) => this with { InStopzetting = false };

    public VerenigingState Apply(VerenigingWerdGeidentificeerdAlsKoepel _) =>
        this with
        {
            Koepelgegevens = Koepelgegevens with { Koepelstatus = Koepelstatus.Koepel },
        };

    public VerenigingState Apply(VerenigingWerdGeidentificeerdAlsGeenKoepel _) =>
        this with
        {
            Koepelgegevens = Koepelgegevens with { Koepelstatus = Koepelstatus.GeenKoepel },
        };

    // No longer saved: a koepelstatus is set back to Onbekend. Kept for the streams that have it.
    public VerenigingState Apply(KoepelstatusWerdTerugGezetNaarNietBepaald _) =>
        this with
        {
            Koepelgegevens = Koepelgegevens with { Koepelstatus = Koepelstatus.NietBepaald },
        };

    public VerenigingState Apply(KoepelstatusWerdTerugGezetNaarOnbekend _) =>
        this with
        {
            Koepelgegevens = Koepelgegevens with { Koepelstatus = Koepelstatus.Onbekend },
        };

    // The privacyverklaring was dropped (2026-12-16). No longer saved; kept for the streams that have it.
    public VerenigingState Apply(KoepelPrivacyverklaringWerdGeaccepteerd _) => this;

    public VerenigingState Apply(KoepelPrivacyverklaringWerdIngetrokken _) => this;

    public VerenigingState Apply(VerenigingWerdNietLangerErkend _) => this with { IsErkend = false };

    public VerenigingState Apply(ErkenningWerdGeschorst @event)
    {
        var erkenning = Erkenningen.Single(c => c.ErkenningId == @event.ErkenningId);

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen.Without(@event.ErkenningId).Append(erkenning.Schors(@event.RedenSchorsing))
            ),
        };
    }

    public VerenigingState Apply(BankrekeningnummerWerdToegevoegdVanuitKBO @event) =>
        this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(Bankrekeningnummers.AppendFromEventData(@event)),
        };

    public VerenigingState Apply(BankrekeningnummerWerdOvergenomenVanuitKBO @event)
    {
        var bankrekeningnummer = Bankrekeningnummers.Single(c => c.BankrekeningnummerId == @event.BankrekeningnummerId);

        return this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(
                Bankrekeningnummers
                    .Without(@event.BankrekeningnummerId)
                    .Append(bankrekeningnummer.WijzigBron(@event.Bron))
            ),
        };
    }

    public VerenigingState Apply(BankrekeningnummerWerdVerwijderdUitKBO @event) =>
        this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(Bankrekeningnummers.Without(@event.BankrekeningnummerId)),
        };

    public VerenigingState Apply(BankrekeningnummerWerdVerwijderd @event) =>
        this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(Bankrekeningnummers.Without(@event.BankrekeningnummerId)),
        };

    public VerenigingState Apply(BankrekeningnummerWerdGewijzigd @event)
    {
        var bankrekeningnummer = Bankrekeningnummers.Single(c => c.BankrekeningnummerId == @event.BankrekeningnummerId);

        return this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(
                Bankrekeningnummers
                    .Without(@event.BankrekeningnummerId)
                    .Append(bankrekeningnummer.WijzigBankrekeningnummer(@event.Doel, @event.Titularissen))
            ),
        };
    }

    public VerenigingState Apply(AanwezigheidBankrekeningnummerValidatieDocumentWerdBevestigd @event)
    {
        var bankrekeningnummer = Bankrekeningnummers.Single(c => c.BankrekeningnummerId == @event.BankrekeningnummerId);

        return this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(
                Bankrekeningnummers
                    .Without(@event.BankrekeningnummerId)
                    .Append(
                        bankrekeningnummer.VoegValidatieBankrekeningnummerToe(
                            @event.BevestigdDoor.OvoCode,
                            @event.BevestigdDoor.Naam
                        )
                    )
            ),
        };
    }

    public VerenigingState Apply(AanwezigheidBankrekeningnummerValidatieDocumentWerdOngedaanGemaakt @event)
    {
        var bankrekeningnummer = Bankrekeningnummers.Single(c => c.BankrekeningnummerId == @event.BankrekeningnummerId);

        var bevestigdDoorZonderGeannuleerde = bankrekeningnummer
            .BevestigdDoor.Where(x => x.OvoCode != @event.OngedaanGemaaktDoor)
            .ToArray();

        return this with
        {
            Bankrekeningnummers = Bankrekeningnummers.Hydrate(
                Bankrekeningnummers
                    .Without(@event.BankrekeningnummerId)
                    .Append(
                        Bankrekeningnummer.Hydrate(
                            @event.BankrekeningnummerId,
                            bankrekeningnummer.Iban.Value,
                            bankrekeningnummer.Doel,
                            bankrekeningnummer.Titularissen.Value,
                            bankrekeningnummer.Bron,
                            bevestigdDoorZonderGeannuleerde
                        )
                    )
            ),
        };
    }

    public VerenigingState Apply(KszSyncHeeftVertegenwoordigerBevestigd @event)
    {
        var vertegenwoordiger = Vertegenwoordigers.SingleOrDefault(x =>
            x.VertegenwoordigerId == @event.VertegenwoordigerId
        );

        if (vertegenwoordiger is null)
            return this;

        return this with
        {
            Vertegenwoordigers = Vertegenwoordigers.Hydrate(
                Vertegenwoordigers
                    .Without(@event.VertegenwoordigerId)
                    .Append(vertegenwoordiger with { BevestigdDoorKsz = true })
            ),
        };
    }

    public VerenigingState Apply(ErkenningWerdVerlopen @event)
    {
        var erkenning = Erkenningen.SingleOrDefault(x => x.ErkenningId == @event.ErkenningId);

        if (erkenning is null)
            return this;

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen.Without(@event.ErkenningId).Append(erkenning with { Status = ErkenningStatus.Verlopen })
            ),
        };
    }

    public VerenigingState Apply(SchorsingVanErkenningWerdOpgeheven @event)
    {
        var erkenning = Erkenningen.SingleOrDefault(x => x.ErkenningId == @event.ErkenningId);

        if (erkenning is null)
            return this;

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen
                    .Without(@event.ErkenningId)
                    .Append(
                        erkenning with
                        {
                            Status = ErkenningStatus.Hydrate(@event.Status),
                            RedenSchorsing = string.Empty,
                        }
                    )
            ),
        };
    }

    public VerenigingState Apply(ErkenningRedenVanSchorsingWerdGecorrigeerd @event)
    {
        var erkenning = Erkenningen.SingleOrDefault(x => x.ErkenningId == @event.ErkenningId);

        if (erkenning is null)
            return this;

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen
                    .Without(@event.ErkenningId)
                    .Append(erkenning with { RedenSchorsing = @event.RedenSchorsing })
            ),
        };
    }

    public VerenigingState Apply(ErkenningWerdVerwijderd @event)
    {
        var erkenning = Erkenningen.SingleOrDefault(x => x.ErkenningId == @event.ErkenningId);

        if (erkenning is null)
            return this;

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(Erkenningen.Without(@event.ErkenningId)),
        };
    }

    public VerenigingState Apply(ErkenningWerdGewijzigd @event)
    {
        var erkenning = Erkenningen.SingleOrDefault(x => x.ErkenningId == @event.ErkenningId);

        if (erkenning is null)
            return this;

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen
                    .Without(@event.ErkenningId)
                    .Append(
                        erkenning with
                        {
                            ErkenningsPeriode = ErkenningsPeriode.Hydrate(@event.Startdatum, @event.Einddatum),
                            Hernieuwingsdatum = Hernieuwingsdatum.Hydrate(@event.Hernieuwingsdatum),
                            HernieuwingsUrl = HernieuwingsUrl.Hydrate(@event.HernieuwingsUrl ?? string.Empty),
                            Status = ErkenningStatus.Hydrate(@event.Status!),
                        }
                    )
            ),
        };
    }

    public VerenigingState Apply(ErkenningWerdGeactiveerd @event)
    {
        var erkenning = Erkenningen.SingleOrDefault(x => x.ErkenningId == @event.ErkenningId);

        if (erkenning is null)
            return this;

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen.Without(@event.ErkenningId).Append(erkenning with { Status = ErkenningStatus.Actief })
            ),
        };
    }

    public VerenigingState Apply(ErkenningOpvolgersWerdenToegevoegdAlsBeheerder @event)
    {
        var erkenning = Erkenningen.SingleOrDefault(x => x.ErkenningId == @event.ErkenningId);

        if (erkenning is null)
            return this;

        return this with
        {
            Erkenningen = Erkenningen.Hydrate(
                Erkenningen
                    .Without(@event.ErkenningId)
                    .Append(erkenning with { Beheerders = erkenning.Beheerders.Union(@event.Beheerders).ToArray() })
            ),
        };
    }

    public void ThrowIfVerwijderd()
    {
        if (IsVerwijderd)
            throw new VerenigingIsVerwijderd(VCode);
    }

    public void ThrowIfDubbel()
    {
        if (VerenigingStatus is VerenigingStatus.StatusDubbel)
            throw new VerenigingIsDubbel(VCode);
    }

    /// <summary>
    ///     When a bewaartermijn expires, the persoonsgegevens of the vertegenwoordiger may only be deleted if he is no
    ///     vertegenwoordiger anymore (verwijderd, verwijderd uit KBO, overleden), or the vereniging is gestopt or
    ///     verwijderd. Whatever started the bewaartermijn: a stopzetting in KBO can be corrected to actief.
    /// </summary>
    public bool MayDeletePersoonsgegevensOf(int vertegenwoordigerId) =>
        IsVerwijderd
        || IsGestoptAlsoWhenDubbel
        || Vertegenwoordigers.All(v => v.VertegenwoordigerId != vertegenwoordigerId);

    /// <summary>Also when it was gestopt before it was marked as dubbel.</summary>
    private bool IsGestoptAlsoWhenDubbel =>
        VerenigingStatus
            is VerenigingStatus.StatusGestopt
                or VerenigingStatus.StatusDubbel { VorigeVerenigingStatus: VerenigingStatus.StatusGestopt };
}
