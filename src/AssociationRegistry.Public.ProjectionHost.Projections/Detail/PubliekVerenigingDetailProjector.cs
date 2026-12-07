namespace AssociationRegistry.Public.ProjectionHost.Projections.Detail;

using Contracts.JsonLdContext;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Adressen;
using DecentraalBeheer.Vereniging.Erkenningen;
using Events;
using Extensions;
using Formats;
using Framework;
using JasperFx.Events;
using Marten;
using Schema.Detail;
using Vereniging;
using AdresFormatter = Formats.AdresFormatter;
using Doelgroep = Schema.Detail.Doelgroep;
using IEvent = JasperFx.Events.IEvent;
using VerenigingStatus = Schema.Constants.VerenigingStatus;

public static class PubliekVerenigingDetailProjector
{
    public static PubliekVerenigingDetailDocument Create(IEvent<FeitelijkeVerenigingWerdGeregistreerd> @event) =>
        CreateVerenigingZonderEigenRechtspersoonlijkheidDocument(@event);

    public static PubliekVerenigingDetailDocument Create(
        IEvent<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> @event
    ) => CreateVerenigingZonderEigenRechtspersoonlijkheidDocument(@event);

    private static PubliekVerenigingDetailDocument CreateVerenigingZonderEigenRechtspersoonlijkheidDocument(
        IEvent<IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> @event
    )
    {
        return new()
        {
            JsonLdMetadataType = JsonLdType.FeitelijkeVereniging.Type,
            VCode = @event.Data.VCode,
            Verenigingstype = MapVerenigingstype(@event.Data),
            Verenigingssubtype = MapVerenigingssubtype(@event.Data),
            Naam = @event.Data.Naam,
            KorteNaam = @event.Data.KorteNaam,
            KorteBeschrijving = @event.Data.KorteBeschrijving,
            IsUitgeschrevenUitPubliekeDatastroom = @event.Data.IsUitgeschrevenUitPubliekeDatastroom,
            Startdatum = @event.Data.Startdatum,
            Doelgroep = MapDoelgroep(@event.Data.Doelgroep, @event.Data.VCode),
            DatumLaatsteAanpassing = @event.GetHeaderInstant(MetadataHeaderNames.Tijdstip).FormatAsBelgianDate(),
            Status = VerenigingStatus.Actief,
            Contactgegevens = @event
                .Data.Contactgegevens.Select(c => new PubliekVerenigingDetailDocument.Types.Contactgegeven
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Contactgegeven.CreateWithIdValues(@event.Data.VCode, c.ContactgegevenId.ToString()),
                        JsonLdType.Contactgegeven.Type
                    ),
                    ContactgegevenId = c.ContactgegevenId,
                    Contactgegeventype = c.Contactgegeventype.ToString(),
                    Waarde = c.Waarde,
                    Beschrijving = c.Beschrijving,
                    IsPrimair = c.IsPrimair,
                })
                .ToArray(),
            Locaties = @event.Data.Locaties.Select(loc => MapLocatie(@event.Data.VCode, loc)).ToArray(),
            HoofdactiviteitenVerenigingsloket = @event
                .Data.HoofdactiviteitenVerenigingsloket.Select(MapHoofdactiviteit)
                .ToArray(),

            Werkingsgebieden = [],

            Sleutels =
            [
                new()
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Sleutel.CreateWithIdValues(@event.Data.VCode, Sleutelbron.VR.Waarde),
                        JsonLdType.Sleutel.Type
                    ),
                    Bron = Sleutelbron.VR.Waarde,
                    GestructureerdeIdentificator =
                        new PubliekVerenigingDetailDocument.Types.GestructureerdeIdentificator
                        {
                            JsonLdMetadata = new JsonLdMetadata(
                                JsonLdType.GestructureerdeSleutel.CreateWithIdValues(
                                    @event.Data.VCode,
                                    Sleutelbron.VR.Waarde
                                ),
                                JsonLdType.GestructureerdeSleutel.Type
                            ),
                            Nummer = @event.Data.VCode,
                        },
                    Waarde = @event.Data.VCode,
                    CodeerSysteem = CodeerSysteem.VR,
                },
            ],
        };
    }

    private static PubliekVerenigingDetailDocument.Types.Verenigingstype MapVerenigingstype(
        IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd data
    )
    {
        return data switch
        {
            FeitelijkeVerenigingWerdGeregistreerd => new PubliekVerenigingDetailDocument.Types.Verenigingstype
            {
                Code = Verenigingstype.FeitelijkeVereniging.Code,
                Naam = Verenigingstype.FeitelijkeVereniging.Naam,
            },
            VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd =>
                new PubliekVerenigingDetailDocument.Types.Verenigingstype
                {
                    Code = Verenigingstype.VZER.Code,
                    Naam = Verenigingstype.VZER.Naam,
                },
            _ => throw new ArgumentOutOfRangeException(nameof(data)),
        };
    }

    private static PubliekVerenigingDetailDocument.Types.Verenigingssubtype? MapVerenigingssubtype(
        IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd data
    )
    {
        return data switch
        {
            FeitelijkeVerenigingWerdGeregistreerd => null,
            VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd =>
                new PubliekVerenigingDetailDocument.Types.Verenigingssubtype()
                {
                    Code = string.Empty,
                    Naam = string.Empty,
                },
            _ => throw new ArgumentOutOfRangeException(nameof(data)),
        };
    }

    public static PubliekVerenigingDetailDocument Create(
        IEvent<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd> verenigingMetRechtspersoonlijkheidWerdGeregistreerd
    ) =>
        new()
        {
            JsonLdMetadataType = JsonLdType.VerenigingMetRechtspersoonlijkheid.Type,
            VCode = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
            Verenigingstype = new PubliekVerenigingDetailDocument.Types.Verenigingstype
            {
                Code = Verenigingstype.Parse(verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Rechtsvorm).Code,
                Naam = Verenigingstype.Parse(verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Rechtsvorm).Naam,
            },
            Verenigingssubtype = null,
            Naam = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Naam,
            Roepnaam = string.Empty,
            KorteNaam = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.KorteNaam,
            KorteBeschrijving = string.Empty,
            Startdatum = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Startdatum,
            Doelgroep = new Doelgroep
            {
                JsonLdMetadata = new JsonLdMetadata(
                    JsonLdType.Doelgroep.CreateWithIdValues(
                        verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode
                    ),
                    JsonLdType.Doelgroep.Type
                ),
                Minimumleeftijd = DecentraalBeheer.Vereniging.Doelgroep.StandaardMinimumleeftijd,
                Maximumleeftijd = DecentraalBeheer.Vereniging.Doelgroep.StandaardMaximumleeftijd,
            },
            Rechtsvorm = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Rechtsvorm,
            DatumLaatsteAanpassing = verenigingMetRechtspersoonlijkheidWerdGeregistreerd
                .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
                .FormatAsBelgianDate(),
            IsUitgeschrevenUitPubliekeDatastroom = false,
            Status = VerenigingStatus.Actief,
            Contactgegevens = [],
            Locaties = [],
            HoofdactiviteitenVerenigingsloket = [],
            Sleutels =
            [
                new()
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Sleutel.CreateWithIdValues(
                            verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
                            Sleutelbron.VR.Waarde
                        ),
                        JsonLdType.Sleutel.Type
                    ),
                    Bron = Sleutelbron.VR.Waarde,
                    GestructureerdeIdentificator =
                        new PubliekVerenigingDetailDocument.Types.GestructureerdeIdentificator
                        {
                            JsonLdMetadata = new JsonLdMetadata(
                                JsonLdType.GestructureerdeSleutel.CreateWithIdValues(
                                    verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
                                    Sleutelbron.VR.Waarde
                                ),
                                JsonLdType.GestructureerdeSleutel.Type
                            ),
                            Nummer = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
                        },
                    Waarde = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
                    CodeerSysteem = CodeerSysteem.VR,
                },
                new()
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Sleutel.CreateWithIdValues(
                            verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
                            Sleutelbron.KBO.Waarde
                        ),
                        JsonLdType.Sleutel.Type
                    ),
                    Bron = Sleutelbron.KBO.Waarde,
                    GestructureerdeIdentificator =
                        new PubliekVerenigingDetailDocument.Types.GestructureerdeIdentificator
                        {
                            JsonLdMetadata = new JsonLdMetadata(
                                JsonLdType.GestructureerdeSleutel.CreateWithIdValues(
                                    verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
                                    Sleutelbron.KBO.Waarde
                                ),
                                JsonLdType.GestructureerdeSleutel.Type
                            ),
                            Nummer = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.KboNummer,
                        },
                    Waarde = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.KboNummer,
                    CodeerSysteem = CodeerSysteem.KBO,
                },
            ],
        };

    private static PubliekVerenigingDetailDocument.Types.HoofdactiviteitVerenigingsloket MapHoofdactiviteit(
        Registratiedata.HoofdactiviteitVerenigingsloket arg
    ) =>
        new()
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.Hoofdactiviteit.CreateWithIdValues(arg.Code),
                JsonLdType.Hoofdactiviteit.Type
            ),
            Code = arg.Code,
            Naam = arg.Naam,
        };

    private static PubliekVerenigingDetailDocument.Types.Werkingsgebied MapWerkingsgebied(
        Registratiedata.Werkingsgebied werkingsgebied
    ) =>
        new()
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.Werkingsgebied.CreateWithIdValues(werkingsgebied.Code),
                JsonLdType.Werkingsgebied.Type
            ),
            Code = werkingsgebied.Code,
            Naam = werkingsgebied.Naam,
        };

    public static void Apply(IEvent<NaamWerdGewijzigd> naamWerdGewijzigd, PubliekVerenigingDetailDocument document)
    {
        document.Naam = naamWerdGewijzigd.Data.Naam;
    }

    public static void Apply(
        IEvent<RoepnaamWerdGewijzigd> roepnaamWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Roepnaam = roepnaamWerdGewijzigd.Data.Roepnaam;
    }

    public static void Apply(
        IEvent<StartdatumWerdGewijzigd> startdatumWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Startdatum = startdatumWerdGewijzigd.Data.Startdatum;
    }

    public static void Apply(
        IEvent<StartdatumWerdGewijzigdInKbo> startdatumWerdGewijzigdInKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Startdatum = startdatumWerdGewijzigdInKbo.Data.Startdatum;
    }

    public static void Apply(
        IEvent<KorteNaamWerdGewijzigd> korteNaamWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.KorteNaam = korteNaamWerdGewijzigd.Data.KorteNaam;
    }

    public static void Apply(
        IEvent<KorteBeschrijvingWerdGewijzigd> korteBeschrijvingWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.KorteBeschrijving = korteBeschrijvingWerdGewijzigd.Data.KorteBeschrijving;
    }

    public static void Apply(
        IEvent<DoelgroepWerdGewijzigd> doelgroepWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Doelgroep = new Doelgroep
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.Doelgroep.CreateWithIdValues(doelgroepWerdGewijzigd.StreamKey!),
                JsonLdType.Doelgroep.Type
            ),
            Minimumleeftijd = doelgroepWerdGewijzigd.Data.Doelgroep.Minimumleeftijd,
            Maximumleeftijd = doelgroepWerdGewijzigd.Data.Doelgroep.Maximumleeftijd,
        };
    }

    public static void Apply(
        IEvent<ContactgegevenWerdToegevoegd> contactgegevenWerdToegevoegd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Contactgegevens = Enumerable
            .Append(
                document.Contactgegevens,
                new PubliekVerenigingDetailDocument.Types.Contactgegeven
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Contactgegeven.CreateWithIdValues(
                            contactgegevenWerdToegevoegd.StreamKey!,
                            contactgegevenWerdToegevoegd.Data.ContactgegevenId.ToString()
                        ),
                        JsonLdType.Contactgegeven.Type
                    ),
                    ContactgegevenId = contactgegevenWerdToegevoegd.Data.ContactgegevenId,
                    Contactgegeventype = contactgegevenWerdToegevoegd.Data.Contactgegeventype,
                    Waarde = contactgegevenWerdToegevoegd.Data.Waarde,
                    Beschrijving = contactgegevenWerdToegevoegd.Data.Beschrijving,
                    IsPrimair = contactgegevenWerdToegevoegd.Data.IsPrimair,
                }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();
    }

    public static void Apply(
        IEvent<ContactgegevenWerdGewijzigd> contactgegevenWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.Where(c => c.ContactgegevenId != contactgegevenWerdGewijzigd.Data.ContactgegevenId)
            .Append(
                new PubliekVerenigingDetailDocument.Types.Contactgegeven
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Contactgegeven.CreateWithIdValues(
                            contactgegevenWerdGewijzigd.StreamKey!,
                            contactgegevenWerdGewijzigd.Data.ContactgegevenId.ToString()
                        ),
                        JsonLdType.Contactgegeven.Type
                    ),
                    ContactgegevenId = contactgegevenWerdGewijzigd.Data.ContactgegevenId,
                    Contactgegeventype = contactgegevenWerdGewijzigd.Data.Contactgegeventype,
                    Waarde = contactgegevenWerdGewijzigd.Data.Waarde,
                    Beschrijving = contactgegevenWerdGewijzigd.Data.Beschrijving,
                    IsPrimair = contactgegevenWerdGewijzigd.Data.IsPrimair,
                }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();
    }

    public static void Apply(
        IEvent<ContactgegevenWerdVerwijderd> contactgegevenWerdVerwijderd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.Where(c => c.ContactgegevenId != contactgegevenWerdVerwijderd.Data.ContactgegevenId)
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();
    }

    public static void Apply(
        IEvent<LocatieWerdToegevoegd> locatieWerdToegevoegd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Locaties = Enumerable
            .Append(document.Locaties, MapLocatie(document.VCode, locatieWerdToegevoegd.Data.Locatie))
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<LocatieWerdGewijzigd> locatieWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != locatieWerdGewijzigd.Data.Locatie.LocatieId)
            .Append(MapLocatie(document.VCode, locatieWerdGewijzigd.Data.Locatie))
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<LocatieWerdVerwijderd> locatieWerdVerwijderd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != locatieWerdVerwijderd.Data.Locatie.LocatieId)
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<HoofdactiviteitenVerenigingsloketWerdenGewijzigd> hoofactiviteitenVerenigingloketWerdenGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.HoofdactiviteitenVerenigingsloket = hoofactiviteitenVerenigingloketWerdenGewijzigd
            .Data.HoofdactiviteitenVerenigingsloket.Select(
                h => new PubliekVerenigingDetailDocument.Types.HoofdactiviteitVerenigingsloket
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Hoofdactiviteit.CreateWithIdValues(h.Code),
                        JsonLdType.Hoofdactiviteit.Type
                    ),
                    Code = h.Code,
                    Naam = h.Naam,
                }
            )
            .ToArray();
    }

    public static void Apply(
        IEvent<WerkingsgebiedenWerdenNietBepaald> werkingsgebiedenWerdenNietBepaald,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Werkingsgebieden = [];
    }

    public static void Apply(
        IEvent<WerkingsgebiedenWerdenBepaald> werkingsgebiedenWerdenBepaald,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Werkingsgebieden = werkingsgebiedenWerdenBepaald
            .Data.Werkingsgebieden.Select(h => new PubliekVerenigingDetailDocument.Types.Werkingsgebied
            {
                JsonLdMetadata = new JsonLdMetadata(
                    JsonLdType.Werkingsgebied.CreateWithIdValues(h.Code),
                    JsonLdType.Werkingsgebied.Type
                ),
                Code = h.Code,
                Naam = h.Naam,
            })
            .ToArray();
    }

    public static void Apply(
        IEvent<WerkingsgebiedenWerdenGewijzigd> werkingsgebiedenWerdenGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Werkingsgebieden = werkingsgebiedenWerdenGewijzigd
            .Data.Werkingsgebieden.Select(h => new PubliekVerenigingDetailDocument.Types.Werkingsgebied
            {
                JsonLdMetadata = new JsonLdMetadata(
                    JsonLdType.Werkingsgebied.CreateWithIdValues(h.Code),
                    JsonLdType.Werkingsgebied.Type
                ),
                Code = h.Code,
                Naam = h.Naam,
            })
            .ToArray();
    }

    public static void Apply(
        IEvent<WerkingsgebiedenWerdenNietVanToepassing> werkingsgebiedenWerdenNietVanToepassing,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Werkingsgebieden =
        [
            new PubliekVerenigingDetailDocument.Types.Werkingsgebied
            {
                JsonLdMetadata = new JsonLdMetadata(
                    JsonLdType.Werkingsgebied.CreateWithIdValues(Werkingsgebied.NietVanToepassing.Code),
                    JsonLdType.Werkingsgebied.Type
                ),
                Code = Werkingsgebied.NietVanToepassing.Code,
                Naam = Werkingsgebied.NietVanToepassing.Naam,
            },
        ];
    }

    public static void Apply(
        IEvent<VerenigingWerdUitgeschrevenUitPubliekeDatastroom> verenigingWerdVerwijderdUitPubliekeDatastroom,
        PubliekVerenigingDetailDocument document
    )
    {
        document.IsUitgeschrevenUitPubliekeDatastroom = true;
    }

    public static void Apply(
        IEvent<VerenigingWerdIngeschrevenInPubliekeDatastroom> verenigingWerdToegevoegdAanPubliekeDatastroom,
        PubliekVerenigingDetailDocument document
    )
    {
        document.IsUitgeschrevenUitPubliekeDatastroom = false;
    }

    public static void Apply(
        IEvent<MaatschappelijkeZetelWerdOvergenomenUitKbo> maatschappelijkeZetelWerdOvergenomenUitKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Locaties = Enumerable
            .Append(
                document.Locaties,
                MapLocatie(document.VCode, maatschappelijkeZetelWerdOvergenomenUitKbo.Data.Locatie)
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<MaatschappelijkeZetelWerdGewijzigdInKbo> maatschappelijkeZetelWerdGewijzigdInKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != maatschappelijkeZetelWerdGewijzigdInKbo.Data.Locatie.LocatieId)
            .Append(MapLocatie(document.VCode, maatschappelijkeZetelWerdGewijzigdInKbo.Data.Locatie))
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<MaatschappelijkeZetelWerdVerwijderdUitKbo> maatschappelijkeZetelWerdVerwijderdUitKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != maatschappelijkeZetelWerdVerwijderdUitKbo.Data.Locatie.LocatieId)
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<MaatschappelijkeZetelVolgensKBOWerdGewijzigd> maatschappelijkeZetelVolgensKboWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        var maatschappelijkeZetel = document.Locaties.Single(l =>
            l.LocatieId == maatschappelijkeZetelVolgensKboWerdGewijzigd.Data.LocatieId
        );

        maatschappelijkeZetel.Naam = maatschappelijkeZetelVolgensKboWerdGewijzigd.Data.Naam;
        maatschappelijkeZetel.IsPrimair = maatschappelijkeZetelVolgensKboWerdGewijzigd.Data.IsPrimair;

        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != maatschappelijkeZetelVolgensKboWerdGewijzigd.Data.LocatieId)
            .Append(maatschappelijkeZetel)
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<ContactgegevenWerdOvergenomenUitKBO> contactgegevenWerdOvergenomenUitKBO,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Contactgegevens = Enumerable
            .Append(
                document.Contactgegevens,
                new PubliekVerenigingDetailDocument.Types.Contactgegeven
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Contactgegeven.CreateWithIdValues(
                            contactgegevenWerdOvergenomenUitKBO.StreamKey!,
                            contactgegevenWerdOvergenomenUitKBO.Data.ContactgegevenId.ToString()
                        ),
                        JsonLdType.Contactgegeven.Type
                    ),
                    ContactgegevenId = contactgegevenWerdOvergenomenUitKBO.Data.ContactgegevenId,
                    Contactgegeventype = contactgegevenWerdOvergenomenUitKBO.Data.Contactgegeventype,
                    Beschrijving = string.Empty,
                    Waarde = contactgegevenWerdOvergenomenUitKBO.Data.Waarde,
                }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();
    }

    public static void Apply(
        IEvent<ContactgegevenUitKBOWerdGewijzigd> contactgegevenUitKboWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        var contactgegeven = document.Contactgegevens.Single(c =>
            c.ContactgegevenId == contactgegevenUitKboWerdGewijzigd.Data.ContactgegevenId
        );

        contactgegeven.Beschrijving = contactgegevenUitKboWerdGewijzigd.Data.Beschrijving;
        contactgegeven.IsPrimair = contactgegevenUitKboWerdGewijzigd.Data.IsPrimair;

        document.Contactgegevens = document
            .Contactgegevens.Where(c => c.ContactgegevenId != contactgegevenUitKboWerdGewijzigd.Data.ContactgegevenId)
            .Append(contactgegeven)
            .OrderBy(l => l.ContactgegevenId)
            .ToArray();
    }

    public static void Apply(
        IEvent<VerenigingWerdGestopt> verenigingWerdGestopt,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Status = VerenigingStatus.Gestopt;
    }

    public static void Apply(
        IEvent<VerenigingWerdGestoptInKBO> verenigingWerdGestoptInKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Status = VerenigingStatus.Gestopt;
    }

    public static void Apply(
        IEvent<KBOStatusWerdGecorrigeerdNaarActief> verenigingWerdGestoptInKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Status = VerenigingStatus.Actief;
    }

    public static void UpdateMetadata(IEvent @event, PubliekVerenigingDetailDocument document)
    {
        document.DatumLaatsteAanpassing = @event.GetHeaderInstant(MetadataHeaderNames.Tijdstip).FormatAsBelgianDate();
    }

    public static void Apply(
        IEvent<NaamWerdGewijzigdInKbo> naamWerdGewijzigdInKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Naam = naamWerdGewijzigdInKbo.Data.Naam;
    }

    public static void Apply(
        IEvent<KorteNaamWerdGewijzigdInKbo> korteNaamWerdGewijzigdInKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.KorteNaam = korteNaamWerdGewijzigdInKbo.Data.KorteNaam;
    }

    public static void Apply(
        IEvent<ContactgegevenWerdGewijzigdInKbo> contactgegevenWerdGewijzigdUitKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        var contactgegeven = document.Contactgegevens.Single(c =>
            c.ContactgegevenId == contactgegevenWerdGewijzigdUitKbo.Data.ContactgegevenId
        );

        contactgegeven.Waarde = contactgegevenWerdGewijzigdUitKbo.Data.Waarde;

        document.Contactgegevens = document
            .Contactgegevens.Where(c => c.ContactgegevenId != contactgegevenWerdGewijzigdUitKbo.Data.ContactgegevenId)
            .Append(contactgegeven)
            .OrderBy(l => l.ContactgegevenId)
            .ToArray();
    }

    public static void Apply(
        IEvent<ContactgegevenWerdVerwijderdUitKBO> contactgegevenWerdVerwijderdUitKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.Where(c => c.ContactgegevenId != contactgegevenWerdVerwijderdUitKbo.Data.ContactgegevenId)
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();
    }

    public static void Apply(
        IEvent<RechtsvormWerdGewijzigdInKBO> rechtsvormWerdGewijzigdInKbo,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Rechtsvorm = rechtsvormWerdGewijzigdInKbo.Data.Rechtsvorm;

        document.Verenigingstype = new PubliekVerenigingDetailDocument.Types.Verenigingstype
        {
            Code = Verenigingstype.Parse(rechtsvormWerdGewijzigdInKbo.Data.Rechtsvorm).Code,
            Naam = Verenigingstype.Parse(rechtsvormWerdGewijzigdInKbo.Data.Rechtsvorm).Naam,
        };
    }

    public static void Apply(
        IEvent<AdresWerdOvergenomenUitAdressenregister> adresWerdOvergenomenUitAdressenregister,
        PubliekVerenigingDetailDocument document
    )
    {
        var @event = adresWerdOvergenomenUitAdressenregister.Data;
        var locatie = document.Locaties.Single(s => s.LocatieId == @event.LocatieId);

        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != adresWerdOvergenomenUitAdressenregister.Data.LocatieId)
            .Append(
                locatie with
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Locatie.CreateWithIdValues(
                            adresWerdOvergenomenUitAdressenregister.Data.VCode,
                            adresWerdOvergenomenUitAdressenregister.Data.LocatieId.ToString()
                        ),
                        JsonLdType.Locatie.Type
                    ),
                    Adres = Map(
                        adresWerdOvergenomenUitAdressenregister.Data.VCode,
                        adresWerdOvergenomenUitAdressenregister.Data.LocatieId,
                        adresWerdOvergenomenUitAdressenregister.Data.Adres
                    ),
                    Adresvoorstelling = AdresFormatter.ToAdresString(
                        adresWerdOvergenomenUitAdressenregister.Data.Adres
                    ),
                    AdresId = Map(adresWerdOvergenomenUitAdressenregister.Data.AdresId),
                    VerwijstNaar = MapVerwijstNaar(adresWerdOvergenomenUitAdressenregister.Data.AdresId),
                }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<AdresWerdGewijzigdInAdressenregister> adresWerdGewijzigdInAdressenregister,
        PubliekVerenigingDetailDocument document
    )
    {
        var @event = adresWerdGewijzigdInAdressenregister.Data;
        var locatie = document.Locaties.Single(s => s.LocatieId == @event.LocatieId);

        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != adresWerdGewijzigdInAdressenregister.Data.LocatieId)
            .Append(
                locatie with
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Locatie.CreateWithIdValues(
                            adresWerdGewijzigdInAdressenregister.Data.VCode,
                            adresWerdGewijzigdInAdressenregister.Data.LocatieId.ToString()
                        ),
                        JsonLdType.Locatie.Type
                    ),
                    Adres = Map(
                        adresWerdGewijzigdInAdressenregister.Data.VCode,
                        adresWerdGewijzigdInAdressenregister.Data.LocatieId,
                        adresWerdGewijzigdInAdressenregister.Data.Adres
                    ),
                    Adresvoorstelling = AdresFormatter.ToAdresString(adresWerdGewijzigdInAdressenregister.Data.Adres),
                    AdresId = Map(adresWerdGewijzigdInAdressenregister.Data.AdresId),
                    VerwijstNaar = MapVerwijstNaar(adresWerdGewijzigdInAdressenregister.Data.AdresId),
                }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<AdresWerdNietGevondenInAdressenregister> adresWerdNietGevondenInAdressenregister,
        PubliekVerenigingDetailDocument document
    )
    {
        var @event = adresWerdNietGevondenInAdressenregister.Data;
        var locatie = document.Locaties.Single(s => s.LocatieId == @event.LocatieId);

        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != adresWerdNietGevondenInAdressenregister.Data.LocatieId)
            .Append(locatie with { AdresId = null, VerwijstNaar = null })
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<AdresNietUniekInAdressenregister> adresNietUniekInAdressenregister,
        PubliekVerenigingDetailDocument document
    )
    {
        var @event = adresNietUniekInAdressenregister.Data;
        var locatie = document.Locaties.Single(s => s.LocatieId == @event.LocatieId);

        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != adresNietUniekInAdressenregister.Data.LocatieId)
            .Append(locatie with { AdresId = null, VerwijstNaar = null })
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<AdresWerdOntkoppeldVanAdressenregister> adresWerdOntkoppeldVanAdressenregister,
        PubliekVerenigingDetailDocument document
    )
    {
        var @event = adresWerdOntkoppeldVanAdressenregister.Data;
        var locatie = document.Locaties.Single(s => s.LocatieId == @event.LocatieId);

        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != adresWerdOntkoppeldVanAdressenregister.Data.LocatieId)
            .Append(locatie with { AdresId = null, VerwijstNaar = null })
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    private static PubliekVerenigingDetailDocument.Types.Locatie MapLocatie(
        string vCode,
        Registratiedata.Locatie loc
    ) =>
        new()
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.Locatie.CreateWithIdValues(vCode, loc.LocatieId.ToString()),
                JsonLdType.Locatie.Type
            ),
            LocatieId = loc.LocatieId,
            IsPrimair = loc.IsPrimair,
            Naam = loc.Naam,
            Locatietype = loc.Locatietype,
            Adres = Map(vCode, loc.LocatieId, loc.Adres),
            Adresvoorstelling = AdresFormatter.ToAdresString(loc.Adres),
            AdresId = Map(loc.AdresId),
            VerwijstNaar = MapVerwijstNaar(loc.AdresId),
        };

    private static PubliekVerenigingDetailDocument.Types.Locatie.AdresVerwijzing? MapVerwijstNaar(
        Registratiedata.AdresId? adresid
    )
    {
        if (adresid is null)
            return null;

        return new PubliekVerenigingDetailDocument.Types.Locatie.AdresVerwijzing
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.AdresVerwijzing.CreateWithIdValues(adresid.Bronwaarde.Split('/').Last()),
                JsonLdType.AdresVerwijzing.Type
            ),
        };
    }

    private static PubliekVerenigingDetailDocument.Types.Adres? Map(
        string vCode,
        int locatieId,
        Registratiedata.AdresUitAdressenregister? adresUitAdressenregister
    ) =>
        adresUitAdressenregister is null
            ? null
            : new PubliekVerenigingDetailDocument.Types.Adres
            {
                JsonLdMetadata = new JsonLdMetadata(
                    JsonLdType.Adres.CreateWithIdValues(vCode, locatieId.ToString()),
                    JsonLdType.Adres.Type
                ),
                Straatnaam = adresUitAdressenregister.Straatnaam,
                Huisnummer = adresUitAdressenregister.Huisnummer,
                Busnummer = adresUitAdressenregister.Busnummer,
                Postcode = adresUitAdressenregister.Postcode,
                Gemeente = adresUitAdressenregister.Gemeente,
                Land = Adres.België,
            };

    private static PubliekVerenigingDetailDocument.Types.Adres? Map(
        string vCode,
        int locatieId,
        Registratiedata.Adres? adres
    ) =>
        adres is null
            ? null
            : new PubliekVerenigingDetailDocument.Types.Adres
            {
                JsonLdMetadata = new JsonLdMetadata(
                    JsonLdType.Adres.CreateWithIdValues(vCode, locatieId.ToString()),
                    JsonLdType.Adres.Type
                ),
                Straatnaam = adres.Straatnaam,
                Huisnummer = adres.Huisnummer,
                Busnummer = adres.Busnummer,
                Postcode = adres.Postcode,
                Gemeente = adres.Gemeente,
                Land = adres.Land,
            };

    private static PubliekVerenigingDetailDocument.Types.AdresId? Map(Registratiedata.AdresId? locAdresId) =>
        locAdresId is null
            ? null
            : new PubliekVerenigingDetailDocument.Types.AdresId
            {
                Bronwaarde = locAdresId.Bronwaarde,
                Broncode = locAdresId.Broncode,
            };

    private static PubliekVerenigingDetailDocument.Types.AdresId? Map(string broncode, string bronwaarde) =>
        string.IsNullOrEmpty(bronwaarde)
            ? null
            : new PubliekVerenigingDetailDocument.Types.AdresId { Bronwaarde = bronwaarde, Broncode = broncode };

    private static Doelgroep MapDoelgroep(Registratiedata.Doelgroep doelgroep, string vCode) =>
        new()
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.Doelgroep.CreateWithIdValues(vCode),
                JsonLdType.Doelgroep.Type
            ),
            Minimumleeftijd = doelgroep.Minimumleeftijd,
            Maximumleeftijd = doelgroep.Maximumleeftijd,
        };

    public static void Apply(
        IEvent<LocatieDuplicaatWerdVerwijderdNaAdresMatch> locatieWerdVerwijderd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != locatieWerdVerwijderd.Data.VerwijderdeLocatieId)
            .OrderBy(l => l.LocatieId)
            .ToArray();
    }

    public static void Apply(
        IEvent<LidmaatschapWerdToegevoegd> lidmaatschapWerdToegevoegd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Lidmaatschappen = Enumerable
            .Append(
                document.Lidmaatschappen,
                MapLidmaatschap(lidmaatschapWerdToegevoegd.Data.Lidmaatschap, document.VCode)
            )
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();
    }

    private static PubliekVerenigingDetailDocument.Types.Lidmaatschap MapLidmaatschap(
        Registratiedata.Lidmaatschap lidmaatschap,
        string vCode
    ) =>
        new(
            new JsonLdMetadata(
                JsonLdType.Lidmaatschap.CreateWithIdValues(vCode, lidmaatschap.LidmaatschapId.ToString()),
                JsonLdType.Lidmaatschap.Type
            ),
            lidmaatschap.LidmaatschapId,
            lidmaatschap.AndereVereniging,
            lidmaatschap.DatumVan,
            lidmaatschap.DatumTot,
            lidmaatschap.Identificatie,
            lidmaatschap.Beschrijving,
            lidmaatschap.Status
        );

    public static void Apply(
        IEvent<LidmaatschapWerdGewijzigd> lidmaatschapWerdGewijzigd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Where(l => l.LidmaatschapId != lidmaatschapWerdGewijzigd.Data.Lidmaatschap.LidmaatschapId)
            .Append(MapLidmaatschap(lidmaatschapWerdGewijzigd.Data.Lidmaatschap, document.VCode))
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();
    }

    public static void Apply(IEvent<LidmaatschapWerdGeactiveerd> @event, PubliekVerenigingDetailDocument document) =>
        WijzigLidmaatschapStatus(@event.Data.LidmaatschapId, LidmaatschapStatus.Actief, document);

    public static void Apply(IEvent<LidmaatschapWerdVerlopen> @event, PubliekVerenigingDetailDocument document) =>
        WijzigLidmaatschapStatus(@event.Data.LidmaatschapId, LidmaatschapStatus.Verlopen, document);

    private static void WijzigLidmaatschapStatus(
        int lidmaatschapId,
        LidmaatschapStatus status,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Select(l => l.LidmaatschapId == lidmaatschapId ? l with { Status = status.Value } : l)
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();
    }

    public static void Apply(
        IEvent<LidmaatschapWerdVerwijderd> lidmaatschapWerdVerwijderd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Where(l => l.LidmaatschapId != lidmaatschapWerdVerwijderd.Data.Lidmaatschap.LidmaatschapId)
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();
    }

#pragma warning disable CS0618
    /// <summary>
    ///     Neemt de overgenomen gegevens over op de authentieke vereniging.
    ///     Vertegenwoordigers en bankrekeningnummers staan niet in het publieke detail.
    /// </summary>
    public static void Apply(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        var overgenomen = @event.Data.OvergenomenGegevens;
        var basisgegevens = overgenomen.Basisgegevens;

        if (basisgegevens.KorteNaam is not null)
            document.KorteNaam = basisgegevens.KorteNaam.NieuweWaarde;

        if (basisgegevens.KorteBeschrijving is not null)
            document.KorteBeschrijving = basisgegevens.KorteBeschrijving.NieuweWaarde;

        if (basisgegevens.Startdatum is not null)
            document.Startdatum = basisgegevens.Startdatum.NieuweWaarde;

        if (basisgegevens.Doelgroep is not null)
            document.Doelgroep = new Doelgroep
            {
                JsonLdMetadata = new JsonLdMetadata(
                    JsonLdType.Doelgroep.CreateWithIdValues(document.VCode),
                    JsonLdType.Doelgroep.Type
                ),
                Minimumleeftijd = basisgegevens.Doelgroep.NieuweWaarde.Minimumleeftijd,
                Maximumleeftijd = basisgegevens.Doelgroep.NieuweWaarde.Maximumleeftijd,
            };

        document.HoofdactiviteitenVerenigingsloket = document
            .HoofdactiviteitenVerenigingsloket.AddOrReplace(
                overgenomen.Hoofdactiviteiten.Select(x => MapHoofdactiviteit(x.NieuweWaarde)),
                h => h.Code
            )
            .ToArray();

        document.Werkingsgebieden = document
            .Werkingsgebieden.AddOrReplace(
                overgenomen.Werkingsgebieden.Select(x => MapWerkingsgebied(x.NieuweWaarde)),
                w => w.Code
            )
            .ToArray();

        document.Contactgegevens = document
            .Contactgegevens.AddOrReplace(
                overgenomen.Contactgegevens.Select(x => MapContactgegeven(document.VCode, x.NieuweWaarde)),
                c => c.ContactgegevenId
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.Locaties = document
            .Locaties.AddOrReplace(
                overgenomen.Locaties.Select(x => MapLocatie(document.VCode, x.NieuweWaarde)),
                l => l.LocatieId
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.Erkenningen = document
            .Erkenningen.AddOrReplace(
                overgenomen.Erkenningen.Select(x => MapErkenning(document.VCode, x.NieuweWaarde)),
                e => e.ErkenningId
            )
            .OrderBy(e => e.ErkenningId)
            .ToArray();

        document.Lidmaatschappen = document
            .Lidmaatschappen.AddOrReplace(
                overgenomen.Lidmaatschappen.Select(x => MapLidmaatschap(x.NieuweWaarde, document.VCode)),
                l => l.LidmaatschapId
            )
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();

        if (overgenomen.SubverenigingVan is not null)
        {
            var subverenigingVan = overgenomen.SubverenigingVan.NieuweWaarde;

            document.Verenigingssubtype = new PubliekVerenigingDetailDocument.Types.Verenigingssubtype
            {
                Code = VerenigingssubtypeCode.Subvereniging.Code,
                Naam = VerenigingssubtypeCode.Subvereniging.Naam,
            };

            document.SubverenigingVan = new PubliekVerenigingDetailDocument.Types.SubverenigingVan
            {
                AndereVereniging = subverenigingVan.AndereVereniging,
                AndereVerenigingNaam = subverenigingVan.AndereVerenigingNaam,
                Identificatie = subverenigingVan.Identificatie,
                Beschrijving = subverenigingVan.Beschrijving,
            };
        }
    }
#pragma warning restore CS0618

    private static PubliekVerenigingDetailDocument.Types.Contactgegeven MapContactgegeven(
        string vCode,
        Registratiedata.Contactgegeven contactgegeven
    ) =>
        new()
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.Contactgegeven.CreateWithIdValues(vCode, contactgegeven.ContactgegevenId.ToString()),
                JsonLdType.Contactgegeven.Type
            ),
            ContactgegevenId = contactgegeven.ContactgegevenId,
            Contactgegeventype = contactgegeven.Contactgegeventype,
            Waarde = contactgegeven.Waarde,
            Beschrijving = contactgegeven.Beschrijving,
            IsPrimair = contactgegeven.IsPrimair,
        };

    private static PubliekVerenigingDetailDocument.Types.Erkenning MapErkenning(
        string vCode,
        SamenvoegingDubbeleVereniging.Erkenning erkenning
    ) =>
        new()
        {
            JsonLdMetadata = new JsonLdMetadata(
                JsonLdType.Erkenning.CreateWithIdValues(vCode, erkenning.ErkenningId.ToString()),
                JsonLdType.Erkenning.Type
            ),
            ErkenningId = erkenning.ErkenningId,
            GeregistreerdDoor = new PubliekVerenigingDetailDocument.Types.GegevensInitiator
            {
                OvoCode = erkenning.GeregistreerdDoor.OvoCode,
                Naam = erkenning.GeregistreerdDoor.Naam,
            },
            IpdcProduct = new PubliekVerenigingDetailDocument.Types.IpdcProduct
            {
                Nummer = erkenning.IpdcProduct.Nummer,
                Naam = erkenning.IpdcProduct.Naam,
            },
            Startdatum = erkenning.Startdatum,
            Einddatum = erkenning.Einddatum,
            Hernieuwingsdatum = erkenning.Hernieuwingsdatum,
            HernieuwingsUrl = erkenning.HernieuwingsUrl,
            RedenSchorsing = erkenning.RedenSchorsing,
            Status = erkenning.Status,
        };

    public static void Apply(
        IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> verenigingWerdGemarkeerdAlsDubbel,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Status = VerenigingStatus.Dubbel;
    }

    public static void Apply(
        IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> weigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Status = weigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt.Data.VorigeStatus;
    }

    public static void Apply(
        IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> markeringDubbeleVerengingWerdGecorrigeerd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Status = markeringDubbeleVerengingWerdGecorrigeerd.Data.VorigeStatus;
    }

    public static void Apply(
        IEvent<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Verenigingstype = new PubliekVerenigingDetailDocument.Types.Verenigingstype
        {
            Code = Verenigingstype.VZER.Code,
            Naam = Verenigingstype.VZER.Naam,
        };

        document.Verenigingssubtype = new PubliekVerenigingDetailDocument.Types.Verenigingssubtype()
        {
            Code = string.Empty,
            Naam = string.Empty,
        };
    }

    public static void Apply(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Verenigingssubtype = new PubliekVerenigingDetailDocument.Types.Verenigingssubtype
        {
            Code = VerenigingssubtypeCode.FeitelijkeVereniging.Code,
            Naam = VerenigingssubtypeCode.FeitelijkeVereniging.Naam,
        };

        document.SubverenigingVan = null;
    }

    public static void Apply(
        IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Verenigingssubtype = new PubliekVerenigingDetailDocument.Types.Verenigingssubtype
        {
            Code = VerenigingssubtypeCode.Subvereniging.Code,
            Naam = VerenigingssubtypeCode.Subvereniging.Naam,
        };

        document.SubverenigingVan = new PubliekVerenigingDetailDocument.Types.SubverenigingVan
        {
            AndereVereniging = @event.Data.SubverenigingVan.AndereVereniging,
            AndereVerenigingNaam = @event.Data.SubverenigingVan.AndereVerenigingNaam,
            Identificatie = @event.Data.SubverenigingVan.Identificatie,
            Beschrijving = @event.Data.SubverenigingVan.Beschrijving,
        };
    }

    public static void Apply(IEvent<SubverenigingRelatieWerdGewijzigd> @event, PubliekVerenigingDetailDocument document)
    {
        document.SubverenigingVan = document.SubverenigingVan! with
        {
            AndereVereniging = @event.Data.AndereVereniging,
            AndereVerenigingNaam = @event.Data.AndereVerenigingNaam,
        };
    }

    public static void Apply(
        IEvent<SubverenigingDetailsWerdenGewijzigd> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.SubverenigingVan = document.SubverenigingVan! with
        {
            Identificatie = @event.Data.Identificatie,
            Beschrijving = @event.Data.Beschrijving,
        };
    }

    public static void Apply(
        IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Verenigingssubtype = new PubliekVerenigingDetailDocument.Types.Verenigingssubtype
        {
            Code = VerenigingssubtypeCode.NietBepaald.Code,
            Naam = VerenigingssubtypeCode.NietBepaald.Naam,
        };

        document.SubverenigingVan = null;
    }

    public static void Apply(
        IEvent<ErkenningWerdGeregistreerd> erkenningWerdGeregistreerd,
        PubliekVerenigingDetailDocument document
    )
    {
        document.Erkenningen = document
            .Erkenningen.Append(
                new PubliekVerenigingDetailDocument.Types.Erkenning
                {
                    JsonLdMetadata = new JsonLdMetadata(
                        JsonLdType.Erkenning.CreateWithIdValues(
                            erkenningWerdGeregistreerd.StreamKey!,
                            erkenningWerdGeregistreerd.Data.ErkenningId.ToString()
                        ),
                        JsonLdType.Erkenning.Type
                    ),
                    ErkenningId = erkenningWerdGeregistreerd.Data.ErkenningId,
                    GeregistreerdDoor = new PubliekVerenigingDetailDocument.Types.GegevensInitiator
                    {
                        OvoCode = erkenningWerdGeregistreerd.Data.GeregistreerdDoor.OvoCode,
                        Naam = erkenningWerdGeregistreerd.Data.GeregistreerdDoor.Naam,
                    },
                    IpdcProduct = new PubliekVerenigingDetailDocument.Types.IpdcProduct
                    {
                        Nummer = erkenningWerdGeregistreerd.Data.IpdcProduct.Nummer,
                        Naam = erkenningWerdGeregistreerd.Data.IpdcProduct.Naam,
                    },
                    Startdatum = erkenningWerdGeregistreerd.Data.Startdatum,
                    Einddatum = erkenningWerdGeregistreerd.Data.Einddatum,
                    Hernieuwingsdatum = erkenningWerdGeregistreerd.Data.Hernieuwingsdatum,
                    HernieuwingsUrl = erkenningWerdGeregistreerd.Data.HernieuwingsUrl,
                    RedenSchorsing = string.Empty,
                    Status = erkenningWerdGeregistreerd.Data.Status,
                }
            )
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(
        IEvent<ErkenningWerdGeschorst> erkenningWerdGeschorst,
        PubliekVerenigingDetailDocument document
    )
    {
        var erkenning = document.Erkenningen.Single(c => c.ErkenningId == erkenningWerdGeschorst.Data.ErkenningId);
        document.Erkenningen = document
            .Erkenningen.Where(c => c.ErkenningId != erkenningWerdGeschorst.Data.ErkenningId)
            .Append(
                erkenning with
                {
                    Status = ErkenningStatus.Geschorst.Value,
                    RedenSchorsing = erkenningWerdGeschorst.Data.RedenSchorsing,
                }
            )
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(
        IEvent<SchorsingVanErkenningWerdOpgeheven> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        var erkenning = document.Erkenningen.Single(c => c.ErkenningId == @event.Data.ErkenningId);
        document.Erkenningen = document
            .Erkenningen.Where(c => c.ErkenningId != @event.Data.ErkenningId)
            .Append(erkenning with { Status = @event.Data.Status, RedenSchorsing = string.Empty })
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(
        IEvent<ErkenningRedenVanSchorsingWerdGecorrigeerd> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        var erkenning = document.Erkenningen.Single(c => c.ErkenningId == @event.Data.ErkenningId);
        document.Erkenningen = document
            .Erkenningen.Where(c => c.ErkenningId != @event.Data.ErkenningId)
            .Append(erkenning with { RedenSchorsing = @event.Data.RedenSchorsing })
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(IEvent<ErkenningWerdGewijzigd> @event, PubliekVerenigingDetailDocument document)
    {
        var erkenning = document.Erkenningen.Single(c => c.ErkenningId == @event.Data.ErkenningId);
        document.Erkenningen = document
            .Erkenningen.Where(c => c.ErkenningId != @event.Data.ErkenningId)
            .Append(
                erkenning with
                {
                    Startdatum = @event.Data.Startdatum,
                    Einddatum = @event.Data.Einddatum,
                    Hernieuwingsdatum = @event.Data.Hernieuwingsdatum,
                    HernieuwingsUrl = @event.Data.HernieuwingsUrl,
                    Status = @event.Data.Status,
                }
            )
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(IEvent<ErkenningWerdVerwijderd> @event, PubliekVerenigingDetailDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.Where(c => c.ErkenningId != @event.Data.ErkenningId)
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(IEvent<ErkenningWerdGeactiveerd> @event, PubliekVerenigingDetailDocument document)
    {
        var erkenning = document.Erkenningen.Single(c => c.ErkenningId == @event.Data.ErkenningId);
        document.Erkenningen = document
            .Erkenningen.Where(c => c.ErkenningId != @event.Data.ErkenningId)
            .Append(erkenning with { Status = ErkenningStatus.Actief.Value })
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(IEvent<ErkenningWerdVerlopen> @event, PubliekVerenigingDetailDocument document)
    {
        var erkenning = document.Erkenningen.Single(c => c.ErkenningId == @event.Data.ErkenningId);
        document.Erkenningen = document
            .Erkenningen.Where(c => c.ErkenningId != @event.Data.ErkenningId)
            .Append(erkenning with { Status = ErkenningStatus.Verlopen.Value })
            .OrderBy(c => c.ErkenningId)
            .ToArray();
    }

    public static void Apply(
        IEvent<VerenigingWerdInStopzettingGeplaatst> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.InStopzetting = true;
    }

    public static void Apply(
        IEvent<VerenigingWerdUitStopzettingGehaald> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.InStopzetting = false;
    }

    public static void Apply(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.InStopzetting = false;
    }

    public static void Apply(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel> @event,
        PubliekVerenigingDetailDocument document
    )
    {
        document.InStopzetting = false;
    }
}
