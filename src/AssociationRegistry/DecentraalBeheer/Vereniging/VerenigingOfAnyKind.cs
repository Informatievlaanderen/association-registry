namespace AssociationRegistry.DecentraalBeheer.Vereniging;

using System.Diagnostics.Contracts;
using Adressen;
using AssociationRegistry.Vereniging.Bronnen;
using Bankrekeningen;
using Bankrekeningen.Exceptions;
using Emails;
using Erkenningen;
using Erkenningen.Exceptions;
using Events;
using Events.Factories;
using Exceptions;
using Framework;
using Geotags;
using Grar.AdresMatch;
using Grar.Models;
using ImTools;
using Koepels;
using Koepels.Exceptions;
using Relatieaanvragen;
using Samenvoeging;
using SocialMedias;
using Subtypes.Default;
using Subtypes.NietBepaald;
using Subtypes.Subvereniging;
using TelefoonNummers;
using Wegwijs;

public class VerenigingOfAnyKind : VerenigingsBase, IHydrate<VerenigingState>
{
    public void Hydrate(VerenigingState obj)
    {
        State = obj;
    }

    public Contactgegeven VoegContactgegevenToe(Contactgegeven contactgegeven)
    {
        var toegevoegdContactgegeven = State.Contactgegevens.VoegToe(contactgegeven);

        AddEvent(EventFactory.ContactgegevenWerdToegevoegd(toegevoegdContactgegeven));

        return toegevoegdContactgegeven;
    }

    public void WijzigContactgegeven(int contactgegevenId, string? waarde, string? beschrijving, bool? isPrimair)
    {
        var gewijzigdContactgegeven = State.Contactgegevens.Wijzig(contactgegevenId, waarde, beschrijving, isPrimair);

        if (gewijzigdContactgegeven is null)
            return;

        AddEvent(EventFactory.ContactgegevenWerdGewijzigd(gewijzigdContactgegeven));
    }

    public void VerwijderContactgegeven(int contactgegevenId)
    {
        var verwijderdContactgegeven = State.Contactgegevens.Verwijder(contactgegevenId);
        AddEvent(EventFactory.ContactgegevenWerdVerwijderd(verwijderdContactgegeven));
    }

    public void WijzigVertegenwoordiger(
        int vertegenwoordigerId,
        string? rol,
        string? roepnaam,
        Email? email,
        TelefoonNummer? telefoonNummer,
        TelefoonNummer? mobiel,
        SocialMedia? socialMedia,
        bool? isPrimair
    )
    {
        var gewijzigdeVertegenwoordiger = State.Vertegenwoordigers.Wijzig(
            vertegenwoordigerId,
            rol,
            roepnaam,
            email,
            telefoonNummer,
            mobiel,
            socialMedia,
            isPrimair
        );

        if (gewijzigdeVertegenwoordiger is null)
            return;

        AddEvent(EventFactory.VertegenwoordigerWerdGewijzigd(gewijzigdeVertegenwoordiger));
    }

    public void VerwijderVertegenwoordiger(int vertegenwoordigerId)
    {
        var vertegenwoordiger = State.Vertegenwoordigers.Verwijder(vertegenwoordigerId);
        AddEvent(EventFactory.VertegenwoordigerWerdVerwijderd(vertegenwoordiger));
    }

    public Locatie VoegLocatieToe(Locatie toeTeVoegenLocatie)
    {
        Throw<MaatschappelijkeZetelIsNietToegestaan>.If(
            toeTeVoegenLocatie.Locatietype == Locatietype.MaatschappelijkeZetelVolgensKbo
        );

        var toegevoegdeLocatie = State.Locaties.VoegToe(toeTeVoegenLocatie);

        AddEvent(EventFactory.LocatieWerdToegevoegd(toegevoegdeLocatie));

        return toegevoegdeLocatie;
    }

    public void WijzigLocatie(
        int locatieId,
        string? naam,
        Locatietype? locatietype,
        bool? isPrimair,
        AdresId? adresId,
        Adres? adres
    )
    {
        Throw<MaatschappelijkeZetelIsNietToegestaan>.If(
            locatietype is not null && locatietype == Locatietype.MaatschappelijkeZetelVolgensKbo
        );

        var gewijzigdeLocatie = State.Locaties.Wijzig(locatieId, naam, locatietype, isPrimair, adresId, adres);

        if (gewijzigdeLocatie is null)
            return;

        AddEvent(EventFactory.LocatieWerdGewijzigd(gewijzigdeLocatie));
    }

    public void VerwijderLocatie(int locatieId)
    {
        var locatie = State.Locaties.Verwijder(locatieId);
        AddEvent(EventFactory.LocatieWerdVerwijderd(State.VCode, locatie));
    }

    /// <summary>
    ///     A lidmaatschap added directly, without relatieaanvraag. The andere vereniging is a koepel, and the vereniging
    ///     can become lid as with a lidmaatschapsaanvraag (K6): not a subvereniging, and no open subverenigingsaanvraag.
    /// </summary>
    /// <param name="koepel">The andere vereniging of the lidmaatschap, checked as koepel.</param>
    /// <param name="openRelatieaanvragen">The open relatieaanvragen of this vereniging.</param>
    public Lidmaatschap VoegLidmaatschapToe(
        ToeTeVoegenLidmaatschap lidmaatschap,
        BeoogdeKoepel koepel,
        OpenRelatieaanvragen openRelatieaanvragen,
        DateOnly today
    )
    {
        Throw<LidmaatschapMagNietVerwijzenNaarEigenVereniging>.If(VCode == lidmaatschap.AndereVereniging);

        if (koepel.VCode != lidmaatschap.AndereVereniging)
            throw new ArgumentException(
                $"The koepel '{koepel.VCode}' is not the andere vereniging '{lidmaatschap.AndereVereniging}'.",
                nameof(koepel)
            );

        Throw<VerenigingKanGeenLidWordenWaarvanZijAlReedsSubverenigingIs>.If(
            State.Verenigingssubtype.IsSubverenigingVan(lidmaatschap.AndereVereniging)
        );

        BeoogdLid.Create(State, openRelatieaanvragen);

        return VoegToe(lidmaatschap, today);
    }

    private Lidmaatschap VoegToe(ToeTeVoegenLidmaatschap lidmaatschap, DateOnly today)
    {
        var toegevoegdLidmaatschap = State.Lidmaatschappen.VoegToe(lidmaatschap, today);

        AddEvent(EventFactory.LidmaatschapWerdToegevoegd(VCode, toegevoegdLidmaatschap));

        return toegevoegdLidmaatschap;
    }

    /// <summary>
    ///     A confirmed lidmaatschapsaanvraag: the lidmaatschap starts on the bevestigingsdatum, without einddatum. A
    ///     subtype leeg or NB becomes FV: a lid of a koepel is a feitelijke vereniging (story 12). The
    ///     relatieaanvraag already checked the koepel and the rules.
    /// </summary>
    public void WordLidVanKoepel(
        VCode koepel,
        string koepelNaam,
        DateOnly bevestigingsDatum,
        LidmaatschapIdentificatie identificatie,
        LidmaatschapBeschrijving beschrijving
    )
    {
        VoegToe(
            new ToeTeVoegenLidmaatschap(
                koepel,
                koepelNaam,
                new Geldigheidsperiode(new GeldigVan(bevestigingsDatum), GeldigTot.Infinite),
                identificatie,
                beschrijving
            ),
            bevestigingsDatum
        );

        if (State.Verenigingssubtype is DefaultSubtype or NietBepaaldSubtype)
            AddEvent(EventFactory.SubtypeWerdVerfijndNaarFeitelijkeVereniging(VCode));
    }

    /// <summary>
    ///     A confirmed subverenigingsaanvraag. The relatieaanvraag already checked that this is a vereniging zonder
    ///     eigen rechtspersoonlijkheid with subtype leeg or NB.
    /// </summary>
    public void WordSubverenigingVanKoepel(
        VCode koepel,
        string koepelNaam,
        SubverenigingIdentificatie identificatie,
        SubverenigingBeschrijving beschrijving
    ) =>
        AddEvent(
            EventFactory.VerenigingssubtypeWerdVerfijndNaarSubvereniging(
                VCode,
                koepel,
                koepelNaam,
                identificatie,
                beschrijving
            )
        );

    public void VerwijderLidmaatschap(LidmaatschapId lidmaatschapId)
    {
        var locatie = State.Lidmaatschappen.Verwijder(lidmaatschapId);
        AddEvent(EventFactory.LidmaatschapWerdVerwijderd(State.VCode, locatie));
    }

    /// <summary>
    ///     A lidmaatschap that had ended and runs again after the change is a new lidmaatschap for K6: the vereniging
    ///     must be able to become lid. Any other change is allowed, also for a lidmaatschap that breaks K6 already.
    /// </summary>
    /// <param name="openRelatieaanvragen">The open relatieaanvragen of this vereniging.</param>
    public void WijzigLidmaatschap(
        TeWijzigenLidmaatschap lidmaatschap,
        OpenRelatieaanvragen openRelatieaanvragen,
        DateOnly today
    )
    {
        var huidigLidmaatschap = State.Lidmaatschappen.Get(lidmaatschap.LidmaatschapId);
        var gewijzigdLidmaatschap = State.Lidmaatschappen.Wijzig(lidmaatschap, today);

        if (gewijzigdLidmaatschap is null)
            return;

        if (!huidigLidmaatschap.IsNietBeeindigd(today) && gewijzigdLidmaatschap.IsNietBeeindigd(today))
            BeoogdLid.Create(State, openRelatieaanvragen);

        AddEvent(EventFactory.LidmaatschapWerdGewijzigd(VCode, gewijzigdLidmaatschap));
    }

    /// <summary>The andere vereniging of a lidmaatschap, if the vereniging has it.</summary>
    public VCode? AndereVerenigingVanLidmaatschap(LidmaatschapId lidmaatschapId) =>
        State.Lidmaatschappen.HasKey(lidmaatschapId) ? State.Lidmaatschappen[lidmaatschapId].AndereVereniging : null;

    /// <summary>
    ///     From the job of the scheduled host: the status of the lidmaatschap for today. A command can come more than
    ///     once, so a lidmaatschap that is gone, or whose status is already right, changes nothing.
    /// </summary>
    public void ActualiseerLidmaatschapStatus(LidmaatschapId lidmaatschapId, DateOnly today)
    {
        if (!State.Lidmaatschappen.HasKey(lidmaatschapId))
            return;

        var lidmaatschap = State.Lidmaatschappen[lidmaatschapId];
        var geactualiseerd = lidmaatschap.Actualiseer(today);

        if (geactualiseerd.Status == lidmaatschap.Status)
            return;

        if (geactualiseerd.Status == LidmaatschapStatus.Actief)
            AddEvent(EventFactory.LidmaatschapWerdGeactiveerd(VCode, lidmaatschapId));
        else if (geactualiseerd.Status == LidmaatschapStatus.Verlopen)
            AddEvent(EventFactory.LidmaatschapWerdVerlopen(VCode, lidmaatschapId));
    }

    public async Task HeradresseerLocaties(
        List<LocatieWithAdres> locatiesMetAdressen,
        string idempotenceKey,
        IAddressVerrijkingsService addressVerrijkingsService
    )
    {
        if (State.HandledIdempotenceKeys.Contains(idempotenceKey))
            return;

        foreach (var (locatieId, adresDetailResponse) in locatiesMetAdressen)
        {
            if (!State.Locaties.HasKey(locatieId))
                continue;

            var locatie = State.Locaties[locatieId];

            var verrijktAdres = await addressVerrijkingsService.FromAdresAndGrarResponse(
                adresDetailResponse,
                locatie.Adres,
                CancellationToken.None
            );

            var adres = Adres.Hydrate(
                verrijktAdres.AddressResponse.Straatnaam,
                verrijktAdres.AddressResponse.Huisnummer,
                verrijktAdres.AddressResponse.Busnummer,
                verrijktAdres.AddressResponse.Postcode,
                verrijktAdres.Gemeente.Naam,
                Adres.België
            );

            var verrijkteLocatie = locatie.MetAdresUitGrar(adres);

            State.Locaties.ThrowIfCannotAppendOrUpdate(verrijkteLocatie);

            var verrijktAdresUitAdressenRegister = EventFactory.VerrijktAdresUitAdressenregister(verrijktAdres);

            AddEvent(
                new AdresWerdGewijzigdInAdressenregister(
                    VCode,
                    locatieId,
                    adresDetailResponse.AdresId,
                    verrijktAdresUitAdressenRegister.Adres,
                    idempotenceKey
                )
            );
        }
    }

    public async Task SyncAdresLocaties(
        List<LocatieWithAdres> locatiesMetAdressen,
        string idempotenceKey,
        IAddressVerrijkingsService verrijkingService
    )
    {
        if (State.HandledIdempotenceKeys.Contains(idempotenceKey))
            return;

        foreach (var (locatieId, adresDetailResponse) in locatiesMetAdressen)
        {
            if (!State.Locaties.HasKey(locatieId))
                continue;

            var locatie = State.Locaties[locatieId];

            if (locatie.AdresBestaatNietOfIsNietActief(adresDetailResponse))
            {
                if (locatie.HeeftAdresId && locatie.AdresIdKomtOvereenMetGrarIndienBestaand(adresDetailResponse))
                    AddEvent(
                        new AdresWerdOntkoppeldVanAdressenregister(
                            VCode,
                            locatieId,
                            EventFactory.AdresId(locatie.AdresId),
                            EventFactory.Adres(locatie.Adres)
                        )
                    );

                continue;
            }

            var verrijktAdres = await verrijkingService.FromAdresAndGrarResponse(
                adresDetailResponse,
                locatie.Adres,
                CancellationToken.None
            );

            var adres = Adres.Hydrate(
                verrijktAdres.AddressResponse.Straatnaam,
                verrijktAdres.AddressResponse.Huisnummer,
                verrijktAdres.AddressResponse.Busnummer,
                verrijktAdres.AddressResponse.Postcode,
                verrijktAdres.Gemeente.Naam,
                Adres.België
            );

            var verrijkteLocatie = locatie.VerrijkMet(adres);
            // TODO: if locatie is duplicatie verwijder duplicate locatie event?
            State.Locaties.ThrowIfCannotAppendOrUpdate(verrijkteLocatie);

            if (locatie.Adres != verrijkteLocatie.Adres)
                AddEvent(
                    new AdresWerdGewijzigdInAdressenregister(
                        VCode,
                        locatieId,
                        adresDetailResponse.AdresId,
                        EventFactory.VerrijktAdresUitAdressenregister(verrijktAdres)!.Adres,
                        idempotenceKey
                    )
                );
        }
    }

    public AdresMatchRequest CreateAdresMatchRequest(int locatieId)
    {
        var locatie = State.Locaties.SingleOrDefault(s => s.LocatieId == locatieId);

        return new AdresMatchRequest(locatie);
    }

    public void ProcessAdresMatchResult(AdresMatchResult result, int locatieId)
    {
        var locatie = State.Locaties.SingleOrDefault(s => s.LocatieId == locatieId);
        var @event = result.ToEvent(VCode, locatieId);

        if (@event is not AdresWerdOvergenomenUitAdressenregister adresWerdOvergenomen)
        {
            AddEvent(@event);

            return;
        }

        if (!NieuweWaardenIndienWerdOvergenomen(adresWerdOvergenomen, locatie))
        {
            AddEvent(
                new AdresHeeftGeenVerschillenMetAdressenregister(
                    VCode,
                    locatieId,
                    adresWerdOvergenomen.AdresId,
                    adresWerdOvergenomen.Adres
                )
            );

            return;
        }

        var stateLocatie = State.Locaties.SingleOrDefault(sod =>
            sod.LocatieId != locatieId
            && sod.AdresId is not null
            && sod.AdresId == adresWerdOvergenomen.AdresId
            && sod.Naam == locatie.Naam
            && sod.Locatietype == locatie.Locatietype
        );

        if (stateLocatie is not null)
        {
            var verwijderdeLocatieId =
                !stateLocatie.IsPrimair && locatie.IsPrimair ? stateLocatie.LocatieId : locatieId;

            var behoudenLocatieId = verwijderdeLocatieId == locatieId ? stateLocatie.LocatieId : locatieId;

            AddEvent(adresWerdOvergenomen with { VCode = VCode, LocatieId = locatieId });

            AddEvent(
                new LocatieDuplicaatWerdVerwijderdNaAdresMatch(
                    VCode,
                    verwijderdeLocatieId,
                    behoudenLocatieId,
                    locatie.Naam,
                    adresWerdOvergenomen.AdresId
                )
            );

            return;
        }

        AddEvent(adresWerdOvergenomen);
    }

    // public async Task ProbeerAdresTeMatchen(IGrarClient grarClient, int locatieId, CancellationToken cancellationToken)
    // {
    //     var locatie = State.Locaties.SingleOrDefault(s => s.LocatieId == locatieId);
    //
    //     try
    //     {
    //         var @event = await LegacyAdresMatchWrapperService.GetAdresMatchEvent(locatieId, locatie, grarClient, cancellationToken, VCode);
    //
    //         if (@event is not AdresWerdOvergenomenUitAdressenregister adresWerdOvergenomen)
    //         {
    //             AddEvent(@event);
    //
    //             return;
    //         }
    //
    //         if (!NieuweWaardenIndienWerdOvergenomen(adresWerdOvergenomen, locatie))
    //         {
    //             AddEvent(new AdresHeeftGeenVerschillenMetAdressenregister(VCode,
    //                                                                       locatieId,
    //                                                                       adresWerdOvergenomen.AdresId,
    //                                                                       adresWerdOvergenomen.Adres));
    //
    //             return;
    //         }
    //
    //         var stateLocatie = State.Locaties.SingleOrDefault(
    //             sod =>
    //                 sod.LocatieId != locatieId &&
    //                 sod.AdresId is not null &&
    //                 sod.AdresId == adresWerdOvergenomen.AdresId &&
    //                 sod.Naam == locatie.Naam &&
    //                 sod.Locatietype == locatie.Locatietype);
    //
    //         if (stateLocatie is not null)
    //         {
    //             var verwijderdeLocatieId = !stateLocatie.IsPrimair && locatie.IsPrimair ? stateLocatie.LocatieId : locatieId;
    //             var behoudenLocatieId = verwijderdeLocatieId == locatieId ? stateLocatie.LocatieId : locatieId;
    //
    //             AddEvent(adresWerdOvergenomen with
    //             {
    //                 VCode = VCode,
    //                 LocatieId = locatieId
    //             });
    //
    //             AddEvent(new LocatieDuplicaatWerdVerwijderdNaAdresMatch(VCode, verwijderdeLocatieId,
    //                                                                     behoudenLocatieId,
    //                                                                     locatie.Naam,
    //                                                                     adresWerdOvergenomen.AdresId));
    //
    //             return;
    //         }
    //
    //         AddEvent(adresWerdOvergenomen);
    //     }
    //     catch (AdressenregisterReturnedNonSuccessStatusCode ex)
    //     {
    //         AddEvent(new AdresKonNietOvergenomenWordenUitAdressenregister(
    //                      VCode,
    //                      locatieId,
    //                      locatie.Adres.ToAdresString(),
    //                      ex.Message
    //                  ));
    //     }
    //     catch(AdressenregisterReturnedNotFoundStatusCode ex)
    //     {
    //         AddEvent(EventFactory.AdresWerdNietGevondenInAdressenregister(VCode, locatie));
    //     }
    // }

    public async Task NeemAdresDetailOver(
        int locatieId,
        IAddressVerrijkingsService verrijkingService,
        CancellationToken cancellationToken
    )
    {
        var locatie = State.Locaties[locatieId];

        var verrijktAdres = await verrijkingService.FromActiefAdresId(locatie.AdresId!, cancellationToken);

        var adres = Adres.Hydrate(
            verrijktAdres.AddressResponse.Straatnaam,
            verrijktAdres.AddressResponse.Huisnummer,
            verrijktAdres.AddressResponse.Busnummer,
            verrijktAdres.AddressResponse.Postcode,
            verrijktAdres.Gemeente.Naam,
            Adres.België
        );

        var decoratedLocatie = locatie.MetAdresUitGrar(adres);
        State.Locaties.ThrowIfCannotAppendOrUpdate(decoratedLocatie);

        var registratieData = EventFactory.VerrijktAdresUitAdressenregister(verrijktAdres);

        AddEvent(
            new AdresWerdOvergenomenUitAdressenregister(
                VCode,
                locatie.LocatieId,
                verrijktAdres.AddressResponse.AdresId,
                registratieData.Adres
            )
        );
    }

    public void OntkoppelLocatie(int locatieId)
    {
        if (!State.Locaties.HasKey(locatieId))
            return;

        var locatie = State.Locaties[locatieId];

        if (locatie.AdresId is null)
            return;

        AddEvent(
            new AdresWerdOntkoppeldVanAdressenregister(
                VCode,
                locatieId,
                EventFactory.AdresId(locatie.AdresId),
                EventFactory.Adres(locatie.Adres)
            )
        );
    }

    public void AanvaardDubbeleVereniging(VCode dubbeleVereniging)
    {
        Throw<InvalidOperationVerenigingKanGeenDubbelWordenVanZichzelf>.If(dubbeleVereniging.Equals(VCode));
        AddEvent(EventFactory.VerenigingAanvaarddeDubbeleVereniging(VCode, dubbeleVereniging));
    }

    /// <summary>
    ///     Voegt de gegevens van de dubbele vereniging samen met deze (authentieke) vereniging, zonder bestaande gegevens
    ///     te overschrijven. De regels staan per groep in <see cref="BasisgegevensSamenvoeging" />,
    ///     <see cref="HoofdactiviteitenSamenvoeging" />, <see cref="WerkingsgebiedenSamenvoeging" />,
    ///     <see cref="ContactgegevensSamenvoeging" />, <see cref="LocatiesSamenvoeging" />,
    ///     <see cref="VertegenwoordigersSamenvoeging" />, <see cref="BankrekeningnummersSamenvoeging" />,
    ///     <see cref="ErkenningenSamenvoeging" /> en <see cref="LidmaatschappenSamenvoeging" />. Subverenigingen worden
    ///     nog niet samengevoegd.
    ///     Bij een vereniging met rechtspersoonlijkheid worden de gegevens die enkel via de KBO bijgewerkt worden niet
    ///     overgenomen, zie <see cref="VerenigingMetRechtspersoonlijkheidSamenvoeging" />.
    ///     Er komt geen event als de dubbele vereniging niets heeft om samen te voegen.
    /// </summary>
    /// <param name="dubbeleVereniging">De vereniging die als dubbel gemarkeerd wordt.</param>
    /// <param name="statusAndereVerenigingen">
    ///     De status van de verenigingen waarbij de dubbele vereniging een lidmaatschap heeft; een lidmaatschap bij een
    ///     verwijderde, dubbele of gestopte vereniging wordt niet overgenomen.
    /// </param>
    public void VoegDubbeleVerenigingSamen(
        VerenigingsBase dubbeleVereniging,
        IReadOnlyDictionary<VCode, AndereVerenigingStatus> statusAndereVerenigingen,
        DateOnly today
    )
    {
        var dubbeleState = dubbeleVereniging.CurrentState;

        var basisgegevens = BasisgegevensSamenvoeging.Merge(State, dubbeleState);
        var hoofdactiviteiten = HoofdactiviteitenSamenvoeging.Merge(
            State.HoofdactiviteitenVerenigingsloket,
            dubbeleState.HoofdactiviteitenVerenigingsloket
        );
        var werkingsgebieden = WerkingsgebiedenSamenvoeging.Merge(
            State.Werkingsgebieden,
            dubbeleState.Werkingsgebieden
        );
        var contactgegevens = ContactgegevensSamenvoeging.Merge(State.Contactgegevens, dubbeleState.Contactgegevens);
        var locaties = LocatiesSamenvoeging.Merge(State.Locaties, dubbeleState.Locaties);
        var vertegenwoordigers = VertegenwoordigersSamenvoeging.Merge(
            State.Vertegenwoordigers,
            dubbeleState.Vertegenwoordigers,
            VerenigingMetRechtspersoonlijkheidSamenvoeging.IsVerenigingMetRechtspersoonlijkheid(State)
        );
        var bankrekeningnummers = BankrekeningnummersSamenvoeging.Merge(
            State.Bankrekeningnummers,
            dubbeleState.Bankrekeningnummers
        );
        var erkenningen = ErkenningenSamenvoeging.Merge(State.Erkenningen, dubbeleState.Erkenningen);
        var lidmaatschappen = LidmaatschappenSamenvoeging.Merge(
            State,
            dubbeleState.Lidmaatschappen,
            statusAndereVerenigingen,
            today
        );

#pragma warning disable CS0618
        var overgenomen = SamenvoegingDubbeleVereniging.OvergenomenGegevensPerGroep<
            Registratiedata.Vertegenwoordiger,
            SamenvoegingDubbeleVereniging.Bankrekeningnummer
        >.WithOnly(basisgegevens.Overgenomen) with
        {
            Hoofdactiviteiten = hoofdactiviteiten.Overgenomen,
            Werkingsgebieden = werkingsgebieden.Overgenomen,
            Contactgegevens = contactgegevens.Overgenomen,
            Locaties = locaties.Overgenomen,
            Vertegenwoordigers = vertegenwoordigers.Overgenomen,
            Bankrekeningnummers = bankrekeningnummers.Overgenomen,
            Erkenningen = erkenningen.Overgenomen,
            Lidmaatschappen = lidmaatschappen.Overgenomen,
        };

        var nietOvergenomen = SamenvoegingDubbeleVereniging.NietOvergenomenGegevensPerGroep.WithOnly(
            basisgegevens.NietOvergenomen
        ) with
        {
            Hoofdactiviteiten = hoofdactiviteiten.NietOvergenomen,
            Werkingsgebieden = werkingsgebieden.NietOvergenomen,
            Contactgegevens = contactgegevens.NietOvergenomen,
            Locaties = locaties.NietOvergenomen,
            Vertegenwoordigers = vertegenwoordigers.NietOvergenomen,
            Bankrekeningnummers = bankrekeningnummers.NietOvergenomen,
            Erkenningen = erkenningen.NietOvergenomen,
            Lidmaatschappen = lidmaatschappen.NietOvergenomen,
        };
#pragma warning restore CS0618

        if (overgenomen.Aantal == 0 && nietOvergenomen.Aantal == 0)
            return;

        AddEvent(
            EventFactory.DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging(
                VCode,
                dubbeleVereniging.VCode,
                overgenomen,
                nietOvergenomen
            )
        );

        // Een overgenomen actieve erkenning kan de vereniging erkend maken.
        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();
    }

    public void AanvaardCorrectieDubbeleVereniging(VCode dubbeleVereniging)
    {
        if (!State.CorresponderendeVCodes.Contains(dubbeleVereniging))
            throw new ApplicationException(
                $"Vereniging kon correctie dubbele vereniging ({dubbeleVereniging}) niet aanvaarden omdat dubbele vereniging "
                    + $"niet voorkomt in de corresponderende VCodes: {string.Join(separator: ',', State.CorresponderendeVCodes)}."
            );

        AddEvent(EventFactory.VerenigingAanvaarddeCorrectieDubbeleVereniging(VCode, dubbeleVereniging));
    }

    [Pure]
    private static bool NieuweWaardenIndienWerdOvergenomen(
        AdresWerdOvergenomenUitAdressenregister @event,
        Locatie locatie
    )
    {
        var adres = Adres.Hydrate(@event.Adres);
        var adresId = AdresId.Hydrate(@event);

        return locatie.Adres != adres || locatie.AdresId != adresId;
    }

    public async Task InitialiseerGeotags(IGeotagsService service)
    {
        if (State.GeotagsGeinitialiseerd)
            return;

        await HerberekenGeotags(service);
    }

    public async Task HerberekenGeotags(IGeotagsService geotagsService)
    {
        var geotags = await geotagsService.CalculateGeotags(State.Locaties, State.Werkingsgebieden);

        if (geotags.Equals(State.Geotags))
            return;

        AddEvent(EventFactory.GeotagsWerdenBepaald(VCode, geotags));
    }

    public void WijzigBankrekeningnummer(TeWijzigenBankrekeningnummer teWijzigenBankrekeningnummer)
    {
        var gewijzigdBankrekeningnummer = State.Bankrekeningnummers.Wijzig(teWijzigenBankrekeningnummer);

        if (gewijzigdBankrekeningnummer is null)
            return;

        AddEvent(
            new BankrekeningnummerWerdGewijzigd(
                gewijzigdBankrekeningnummer.BankrekeningnummerId,
                gewijzigdBankrekeningnummer.Doel,
                gewijzigdBankrekeningnummer.Titularissen.Value
            )
        );
    }

    public void Valideer(int bankrekeningnummerId, GegevensInitiator initiator)
    {
        var bankrekeningnummer = State.Bankrekeningnummers.SingleOrDefault(x =>
            x.BankrekeningnummerId == bankrekeningnummerId
        );

        Throw<BankrekeningnummerIsNietGekend>.If(bankrekeningnummer == null, bankrekeningnummerId.ToString());

        Throw<BankrekeningnummerValidatieIsAlReedsToegevoegd>.If(
            bankrekeningnummer!.BevestigdDoor.Any(x => x.OvoCode == initiator.OvoCode),
            initiator.OvoCode
        );

        AddEvent(
            new AanwezigheidBankrekeningnummerValidatieDocumentWerdBevestigd(
                bankrekeningnummer.BankrekeningnummerId,
                new Registratiedata.GegevensInitiator(initiator.OvoCode, initiator.Naam)
            )
        );
    }

    public void MaakValidatieOngedaan(int bankrekeningnummerId, string initiator)
    {
        var bankrekeningnummer = State.Bankrekeningnummers.SingleOrDefault(x =>
            x.BankrekeningnummerId == bankrekeningnummerId
        );

        Throw<BankrekeningnummerIsNietGekend>.If(bankrekeningnummer == null, bankrekeningnummerId.ToString());

        Throw<ValidatieBankrekeningnummerIsNietGekend>.If(
            !bankrekeningnummer!.BevestigdDoor.Any(x => x.OvoCode == initiator),
            initiator
        );

        AddEvent(
            new AanwezigheidBankrekeningnummerValidatieDocumentWerdOngedaanGemaakt(
                bankrekeningnummer.BankrekeningnummerId,
                initiator
            )
        );
    }

    public int VoegBankrekeningToe(ToeTevoegenBankrekeningnummer bankrekeningnummer)
    {
        var toegevoegdBankrekeningnummer = State.Bankrekeningnummers.VoegToe(bankrekeningnummer);

        AddEvent(
            new BankrekeningnummerWerdToegevoegd(
                toegevoegdBankrekeningnummer.BankrekeningnummerId,
                toegevoegdBankrekeningnummer.Iban.Value,
                toegevoegdBankrekeningnummer.Doel,
                toegevoegdBankrekeningnummer.Titularissen.Value
            )
        );

        return toegevoegdBankrekeningnummer.BankrekeningnummerId;
    }

    public void VerwijderBankrekeningnummer(int bankrekeningnummerId)
    {
        var bankrekeningnummer = State.Bankrekeningnummers.SingleOrDefault(x =>
            x.BankrekeningnummerId == bankrekeningnummerId
        );

        Throw<BankrekeningnummerIsNietGekend>.If(bankrekeningnummer == null, bankrekeningnummerId.ToString());

        Throw<ActieIsNietToegestaanVoorKboBankrekeningnummer>.If(bankrekeningnummer!.Bron == Bron.KBO);

        AddEvent(
            new BankrekeningnummerWerdVerwijderd(bankrekeningnummer.BankrekeningnummerId, bankrekeningnummer.Iban.Value)
        );
    }

    public int RegistreerErkenning(
        TeRegistrerenErkenning erkenning,
        IpdcProduct ipdcProduct,
        GegevensInitiator initiator
    )
    {
        var toegevoegdeErkenning = Erkenning.Create(State.Erkenningen.NextId, erkenning, ipdcProduct, initiator);

        Throw<ErkenningCombinatieBestaatAl>.If(
            !State.Erkenningen.KanErkenningToevoegenMetCombinatie(toegevoegdeErkenning)
        );

        AddEvent(EventFactory.ErkenningWerdGeregistreerd(toegevoegdeErkenning));

        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();

        return toegevoegdeErkenning.ErkenningId;
    }

    private void AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged()
    {
        if (!State.IsErkend && State.Erkenningen.Any(x => x.Status == ErkenningStatus.Actief))
            AddEvent(EventFactory.VerenigingWerdErkend());

        if (State.IsErkend && !State.Erkenningen.Any(x => x.Status == ErkenningStatus.Actief))
            AddEvent(EventFactory.VerenigingWerdNietLangerErkend());
    }

    public async Task SchorsErkenning(
        TeSchorsenErkenning teSchorsenErkenning,
        string initiator,
        IOrganisatieBevoegdheidService organisatieBevoegdheidService
    )
    {
        var huidigeErkenning = State.Erkenningen.GetById(teSchorsenErkenning.ErkenningId);

        var isBevoegd = await ValideerBevoegdheidEnVoegErkenningOpvolgersToeAlsBeheerder(
            initiator,
            organisatieBevoegdheidService,
            huidigeErkenning
        );

        Throw<GiIsNietBevoegd>.If(!isBevoegd);
        Throw<ErkenningIsAlReedsGeschorst>.If(huidigeErkenning.Status == ErkenningStatus.Geschorst);
        Throw<ErkenningRedenSchorsingIsVerplicht>.If(string.IsNullOrEmpty(teSchorsenErkenning.RedenSchorsing));
        Throw<VerlopenErkenningKanNietGeschorstWorden>.If(huidigeErkenning.Status == ErkenningStatus.Verlopen);

        AddEvent(EventFactory.ErkenningWerdGeschorst(teSchorsenErkenning));

        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();
    }

    public async Task HefSchorsingErkenningOp(
        int erkenningId,
        string initiator,
        IOrganisatieBevoegdheidService organisatieBevoegdheidService
    )
    {
        var huidigeErkenning = State.Erkenningen.GetById(erkenningId);

        var isBevoegd = await ValideerBevoegdheidEnVoegErkenningOpvolgersToeAlsBeheerder(
            initiator,
            organisatieBevoegdheidService,
            huidigeErkenning
        );

        Throw<GiIsNietBevoegd>.If(!isBevoegd);
        Throw<ErkenningIsNietGeschorst>.If(huidigeErkenning.Status != ErkenningStatus.Geschorst);

        var today = DateOnly.FromDateTime(DateTime.Today);

        var status = ErkenningStatus.Bepaal(huidigeErkenning.ErkenningsPeriode, today);

        AddEvent(EventFactory.HefSchorsingErkenningOp(huidigeErkenning.ErkenningId, status));

        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();
    }

    public async Task CorrigeerRedenSchorsingErkenning(
        TeCorrigerenRedenSchorsingErkenning teCorrigerenRedenSchorsingErkenning,
        string initiator,
        IOrganisatieBevoegdheidService organisatieBevoegdheidService
    )
    {
        Throw<ErkenningRedenSchorsingIsVerplicht>.If(
            string.IsNullOrEmpty(teCorrigerenRedenSchorsingErkenning.RedenSchorsing)
        );

        var huidigeErkenning = State.Erkenningen.GetById(teCorrigerenRedenSchorsingErkenning.ErkenningId);

        var isBevoegd = await ValideerBevoegdheidEnVoegErkenningOpvolgersToeAlsBeheerder(
            initiator,
            organisatieBevoegdheidService,
            huidigeErkenning
        );

        Throw<GiIsNietBevoegd>.If(!isBevoegd);
        Throw<ErkenningIsNietGeschorst>.If(huidigeErkenning.Status != ErkenningStatus.Geschorst);

        var heeftWijzigingen = huidigeErkenning.RedenSchorsing != teCorrigerenRedenSchorsingErkenning.RedenSchorsing;

        if (!heeftWijzigingen)
            return;

        AddEvent(EventFactory.CorrigeerRedenSchorsingErkenning(teCorrigerenRedenSchorsingErkenning));
    }

    public async Task WijzigErkenning(
        TeWijzigenErkenning teWijzigenErkenning,
        string initiator,
        IOrganisatieBevoegdheidService organisatieBevoegdheidService
    )
    {
        var huidigeErkenning = State.Erkenningen.GetById(teWijzigenErkenning.ErkenningId);

        var isBevoegd = await ValideerBevoegdheidEnVoegErkenningOpvolgersToeAlsBeheerder(
            initiator,
            organisatieBevoegdheidService,
            huidigeErkenning
        );

        Throw<GiIsNietBevoegd>.If(!isBevoegd);
        Throw<RedenVanWijzigingIsVerplicht>.If(teWijzigenErkenning.HeeftGeenGeldigeRedenVanWijziging);
        Throw<MinstensEenTeWijzigenVeldMoetIngevuldZijn>.If(teWijzigenErkenning.HeeftGeenTeWijzigenWaarde);

        var erkenningWijziging = ErkenningWijziging.Create(teWijzigenErkenning, huidigeErkenning);

        var heeftWijzigingen = erkenningWijziging.HeeftWijzigingen(huidigeErkenning);

        if (!heeftWijzigingen)
            return;

        var gewijzigdeErkenning = huidigeErkenning.CreateFromErkenningWijziging(erkenningWijziging);

        Throw<ErkenningCombinatieBestaatAl>.If(
            !State.Erkenningen.KanErkenningWijzigenMetCombinatie(gewijzigdeErkenning)
        );

        AddEvent(EventFactory.ErkenningWerdGewijzigd(gewijzigdeErkenning, teWijzigenErkenning.RedenVanWijziging));

        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();
    }

    public async Task VerwijderErkenning(
        int erkenningId,
        string initiator,
        IOrganisatieBevoegdheidService organisatieBevoegdheidService
    )
    {
        var huidigeErkenning = State.Erkenningen.GetById(erkenningId);

        var isBevoegd = await ValideerBevoegdheidEnVoegErkenningOpvolgersToeAlsBeheerder(
            initiator,
            organisatieBevoegdheidService,
            huidigeErkenning
        );

        Throw<GiIsNietBevoegd>.If(!isBevoegd);
        Throw<ErkenningIsGeschorst>.If(huidigeErkenning.Status == ErkenningStatus.Geschorst);

        AddEvent(EventFactory.ErkenningWerdVerwijderd(erkenningId));

        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();
    }

    public void ActiveerErkenning(int erkenningId)
    {
        var erkenning = State.Erkenningen.GetById(erkenningId);
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (!erkenning.KanGeactiveerdWordenOp(today))
            throw new ErkenningKanNietGeactiveerdWorden(
                erkenningId,
                erkenning.ErkenningsPeriode.Startdatum,
                erkenning.ErkenningsPeriode.Einddatum,
                erkenning.Status
            );

        AddEvent(EventFactory.ErkenningWerdGeactiveerd(erkenningId));

        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();
    }

    public void VerloopErkenning(int erkenningId)
    {
        var erkenning = State.Erkenningen.GetById(erkenningId);
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (!erkenning.KanVerlopenWordenOp(today))
            throw new ErkenningKanNietVerlopenWorden(
                erkenningId,
                erkenning.ErkenningsPeriode.Startdatum,
                erkenning.ErkenningsPeriode.Einddatum,
                erkenning.Status
            );

        AddEvent(EventFactory.ErkenningWerdVerlopen(erkenningId));

        AddVerenigingWerdErkendOrNietLangerErkendIfStatusChanged();
    }

    private async Task<bool> ValideerBevoegdheidEnVoegErkenningOpvolgersToeAlsBeheerder(
        string initiator,
        IOrganisatieBevoegdheidService organisatieBevoegdheidService,
        Erkenning huidigeErkenning
    )
    {
        var isBevoegdeOrganisatie =
            huidigeErkenning.GeregistreerdDoor.OvoCode == initiator || huidigeErkenning.Beheerders.Contains(initiator);

        if (isBevoegdeOrganisatie)
            return true;

        var opvolgers = await organisatieBevoegdheidService.GetOpvolgers(huidigeErkenning.GeregistreerdDoor.OvoCode);
        var isOpvolger = opvolgers.Contains(initiator);

        if (isOpvolger)
            AddEvent(
                EventFactory.ErkenningOpvolgersWerdenToegevoegdAlsBeheerder(huidigeErkenning.ErkenningId, opvolgers)
            );

        return isOpvolger;
    }

    /// <summary>
    /// Wijzigt de koepelstatus en/of de acceptatie van de privacyverklaring.
    /// Een veld dat <c>null</c> is, blijft ongewijzigd.
    /// Enkel een vereniging met rechtspersoonlijkheid kan koepel zijn, en enkel een koepel kan de privacyverklaring accepteren.
    /// Wie geen koepel (meer) is, verliest automatisch de acceptatie van de privacyverklaring.
    /// NietBepaald is enkel de beginwaarde: terugzetten kan enkel naar Onbekend.
    /// </summary>
    public void WijzigKoepelgegevens(Koepelstatus? koepelstatus, bool? privacyVerklaringGeaccepteerd)
    {
        Throw<KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden>.If(koepelstatus is { IsNietBepaald: true });

        var huidigeKoepelgegevens = State.Koepelgegevens;
        var nieuweKoepelstatus = koepelstatus ?? huidigeKoepelgegevens.Koepelstatus;

        Throw<EnkelVerenigingMetRechtspersoonlijkheidKanKoepelZijn>.If(
            nieuweKoepelstatus.IsKoepel && !Verenigingstype.IsKboVereniging(State.Verenigingstype.Code)
        );

        Throw<PrivacyverklaringKanEnkelDoorKoepelGeaccepteerdWorden>.If(
            privacyVerklaringGeaccepteerd == true && !nieuweKoepelstatus.IsKoepel
        );

        var nieuwePrivacyVerklaringGeaccepteerd =
            nieuweKoepelstatus.IsKoepel
            && (privacyVerklaringGeaccepteerd ?? huidigeKoepelgegevens.PrivacyVerklaringGeaccepteerd);

        if (nieuweKoepelstatus != huidigeKoepelgegevens.Koepelstatus)
            AddEvent(KoepelstatusEvent(nieuweKoepelstatus));

        if (nieuwePrivacyVerklaringGeaccepteerd == huidigeKoepelgegevens.PrivacyVerklaringGeaccepteerd)
            return;

        AddEvent(
            nieuwePrivacyVerklaringGeaccepteerd
                ? EventFactory.KoepelPrivacyverklaringWerdGeaccepteerd(VCode)
                : EventFactory.KoepelPrivacyverklaringWerdIngetrokken(VCode)
        );
    }

    private IEvent KoepelstatusEvent(Koepelstatus nieuweKoepelstatus)
    {
        if (nieuweKoepelstatus.IsKoepel)
            return EventFactory.VerenigingWerdGeidentificeerdAlsKoepel(VCode);

        if (nieuweKoepelstatus.IsGeenKoepel)
            return EventFactory.VerenigingWerdGeidentificeerdAlsGeenKoepel(VCode);

        return EventFactory.KoepelstatusWerdTerugGezetNaarOnbekend(VCode);
    }
}
