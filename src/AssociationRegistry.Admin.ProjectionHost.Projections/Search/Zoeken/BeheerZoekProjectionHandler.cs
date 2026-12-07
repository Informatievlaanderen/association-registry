namespace AssociationRegistry.Admin.ProjectionHost.Projections.Search.Zoeken;

using Contracts.JsonLdContext;
using DecentraalBeheer.Vereniging;
using Detail;
using Events;
using Formats;
using JasperFx.Events.Projections;
using Schema;
using Schema.Search;
using Doelgroep = Schema.Search.VerenigingZoekDocument.Types.Doelgroep;
using VerenigingStatus = Schema.Constants.VerenigingStatus;

public class BeheerZoekProjectionHandler
{
    public static readonly ShardName ShardName = new("beheer.elastic.zoeken");

    public void Handle(EventEnvelope<FeitelijkeVerenigingWerdGeregistreerd> message, VerenigingZoekDocument document)
    {
        document.JsonLdMetadataType = JsonLdType.FeitelijkeVereniging.Type;
        document.VCode = message.Data.VCode;

        document.Verenigingstype = new VerenigingZoekDocument.Types.VerenigingsType
        {
            Code = Verenigingstype.FeitelijkeVereniging.Code,
            Naam = Verenigingstype.FeitelijkeVereniging.Naam,
        };

        document.Verenigingssubtype = null;
        document.Naam = message.Data.Naam;
        document.KorteNaam = message.Data.KorteNaam;
        document.Status = VerenigingStatus.Actief;
        document.Locaties = message.Data.Locaties.Select(locatie => Map(locatie, message.VCode)).ToArray();
        document.Startdatum = message.Data.Startdatum?.ToString(WellknownFormats.DateOnly);
        document.Einddatum = null;
        document.Doelgroep = Map(message.Data.Doelgroep, message.VCode);
        document.IsUitgeschrevenUitPubliekeDatastroom = message.Data.IsUitgeschrevenUitPubliekeDatastroom;

        document.HoofdactiviteitenVerenigingsloket = message
            .Data.HoofdactiviteitenVerenigingsloket.Select(
                hoofdactiviteitVerenigingsloket => new VerenigingZoekDocument.Types.HoofdactiviteitVerenigingsloket
                {
                    JsonLdMetadata = CreateJsonLdMetadata(
                        JsonLdType.Hoofdactiviteit,
                        hoofdactiviteitVerenigingsloket.Code
                    ),
                    Code = hoofdactiviteitVerenigingsloket.Code,
                    Naam = hoofdactiviteitVerenigingsloket.Naam,
                }
            )
            .ToArray();

        document.Werkingsgebieden = [];
        document.Lidmaatschappen = [];
        document.CorresponderendeVCodes = [];

        document.Sleutels =
        [
            new VerenigingZoekDocument.Types.Sleutel
            {
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Sleutel, message.VCode, Sleutelbron.VR.Waarde),
                Bron = Sleutelbron.VR,
                Waarde = message.Data.VCode,
                CodeerSysteem = CodeerSysteem.VR,
                GestructureerdeIdentificator = new VerenigingZoekDocument.Types.GestructureerdeIdentificator
                {
                    JsonLdMetadata = CreateJsonLdMetadata(
                        JsonLdType.GestructureerdeSleutel,
                        message.VCode,
                        Sleutelbron.VR.Waarde
                    ),
                    Nummer = message.Data.VCode,
                },
            },
        ];
    }

    public void Handle(
        EventEnvelope<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> message,
        VerenigingZoekDocument zoekDocument
    )
    {
        zoekDocument.JsonLdMetadataType = JsonLdType.FeitelijkeVereniging.Type;
        zoekDocument.VCode = message.Data.VCode;

        zoekDocument.Verenigingstype = new VerenigingZoekDocument.Types.VerenigingsType
        {
            Code = Verenigingstype.VZER.Code,
            Naam = Verenigingstype.VZER.Naam,
        };

        zoekDocument.Verenigingssubtype = new VerenigingZoekDocument.Types.Verenigingssubtype
        {
            Code = string.Empty,
            Naam = string.Empty,
        };

        zoekDocument.Naam = message.Data.Naam;
        zoekDocument.KorteNaam = message.Data.KorteNaam;
        zoekDocument.Status = VerenigingStatus.Actief;
        zoekDocument.Locaties = message.Data.Locaties.Select(locatie => Map(locatie, message.VCode)).ToArray();
        zoekDocument.Startdatum = message.Data.Startdatum?.ToString(WellknownFormats.DateOnly);
        zoekDocument.Einddatum = null;
        zoekDocument.Doelgroep = Map(message.Data.Doelgroep, message.VCode);
        zoekDocument.IsUitgeschrevenUitPubliekeDatastroom = message.Data.IsUitgeschrevenUitPubliekeDatastroom;

        zoekDocument.HoofdactiviteitenVerenigingsloket = message
            .Data.HoofdactiviteitenVerenigingsloket.Select(
                hoofdactiviteitVerenigingsloket => new VerenigingZoekDocument.Types.HoofdactiviteitVerenigingsloket
                {
                    JsonLdMetadata = CreateJsonLdMetadata(
                        JsonLdType.Hoofdactiviteit,
                        hoofdactiviteitVerenigingsloket.Code
                    ),
                    Code = hoofdactiviteitVerenigingsloket.Code,
                    Naam = hoofdactiviteitVerenigingsloket.Naam,
                }
            )
            .ToArray();

        zoekDocument.Werkingsgebieden = [];
        zoekDocument.Lidmaatschappen = [];
        zoekDocument.CorresponderendeVCodes = [];

        zoekDocument.Sleutels =
        [
            new VerenigingZoekDocument.Types.Sleutel
            {
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Sleutel, message.VCode, Sleutelbron.VR.Waarde),
                Bron = Sleutelbron.VR,
                Waarde = message.Data.VCode,
                CodeerSysteem = CodeerSysteem.VR,
                GestructureerdeIdentificator = new VerenigingZoekDocument.Types.GestructureerdeIdentificator
                {
                    JsonLdMetadata = CreateJsonLdMetadata(
                        JsonLdType.GestructureerdeSleutel,
                        message.VCode,
                        Sleutelbron.VR.Waarde
                    ),
                    Nummer = message.Data.VCode,
                },
            },
        ];
    }

    public void Handle(
        EventEnvelope<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd> message,
        VerenigingZoekDocument document
    )
    {
        document.JsonLdMetadataType = JsonLdType.VerenigingMetRechtspersoonlijkheid.Type;
        document.VCode = message.Data.VCode;

        document.Verenigingstype = new VerenigingZoekDocument.Types.VerenigingsType
        {
            Code = Verenigingstype.Parse(message.Data.Rechtsvorm).Code,
            Naam = Verenigingstype.Parse(message.Data.Rechtsvorm).Naam,
        };

        document.Verenigingssubtype = null;
        document.Naam = message.Data.Naam;
        document.Roepnaam = string.Empty;
        document.KorteNaam = message.Data.KorteNaam;
        document.Status = VerenigingStatus.Actief;
        document.Locaties = [];
        document.Startdatum = message.Data.Startdatum?.ToString(WellknownFormats.DateOnly);
        document.Einddatum = null;

        document.Doelgroep = new Doelgroep
        {
            JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Doelgroep, message.VCode),
            Minimumleeftijd = DecentraalBeheer.Vereniging.Doelgroep.StandaardMinimumleeftijd,
            Maximumleeftijd = DecentraalBeheer.Vereniging.Doelgroep.StandaardMaximumleeftijd,
        };

        document.IsUitgeschrevenUitPubliekeDatastroom = false;
        document.HoofdactiviteitenVerenigingsloket = [];
        document.Werkingsgebieden = [];
        document.Lidmaatschappen = [];
        document.CorresponderendeVCodes = [];

        document.Sleutels =
        [
            new VerenigingZoekDocument.Types.Sleutel
            {
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Sleutel, message.VCode, Sleutelbron.VR.Waarde),
                Bron = Sleutelbron.VR,
                Waarde = message.Data.VCode,
                CodeerSysteem = CodeerSysteem.VR,
                GestructureerdeIdentificator = new VerenigingZoekDocument.Types.GestructureerdeIdentificator
                {
                    JsonLdMetadata = CreateJsonLdMetadata(
                        JsonLdType.GestructureerdeSleutel,
                        message.VCode,
                        Sleutelbron.VR.Waarde
                    ),
                    Nummer = message.Data.VCode,
                },
            },
            new VerenigingZoekDocument.Types.Sleutel
            {
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Sleutel, message.VCode, Sleutelbron.KBO.Waarde),
                Bron = Sleutelbron.KBO,
                Waarde = message.Data.KboNummer,
                CodeerSysteem = CodeerSysteem.KBO,
                GestructureerdeIdentificator = new VerenigingZoekDocument.Types.GestructureerdeIdentificator
                {
                    JsonLdMetadata = CreateJsonLdMetadata(
                        JsonLdType.GestructureerdeSleutel,
                        message.VCode,
                        Sleutelbron.KBO.Waarde
                    ),
                    Nummer = message.Data.KboNummer,
                },
            },
        ];
    }

    public void Handle(EventEnvelope<NaamWerdGewijzigd> message, VerenigingZoekDocument document)
    {
        document.Naam = message.Data.Naam;
    }

    public void Handle(EventEnvelope<RoepnaamWerdGewijzigd> message, VerenigingZoekDocument document)
    {
        document.Roepnaam = message.Data.Roepnaam;
    }

    public void Handle(EventEnvelope<KorteNaamWerdGewijzigd> message, VerenigingZoekDocument document)
    {
        document.KorteNaam = message.Data.KorteNaam;
    }

    public void Handle(EventEnvelope<StartdatumWerdGewijzigd> message, VerenigingZoekDocument document) =>
        document.Startdatum = message.Data.Startdatum?.ToString(WellknownFormats.DateOnly);

    public void Handle(EventEnvelope<StartdatumWerdGewijzigdInKbo> message, VerenigingZoekDocument document) =>
        document.Startdatum = message.Data.Startdatum?.ToString(WellknownFormats.DateOnly);

    public void Handle(EventEnvelope<EinddatumWerdGewijzigd> message, VerenigingZoekDocument document) =>
        document.Einddatum = message.Data.Einddatum.ToString(WellknownFormats.DateOnly);

    public void Handle(EventEnvelope<DoelgroepWerdGewijzigd> message, VerenigingZoekDocument document)
    {
        document.Doelgroep = new Doelgroep
        {
            Minimumleeftijd = message.Data.Doelgroep.Minimumleeftijd,
            Maximumleeftijd = message.Data.Doelgroep.Maximumleeftijd,
            JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Doelgroep, message.VCode),
        };
    }

    public void Handle(
        EventEnvelope<HoofdactiviteitenVerenigingsloketWerdenGewijzigd> message,
        VerenigingZoekDocument document
    ) =>
        document.HoofdactiviteitenVerenigingsloket = message
            .Data.HoofdactiviteitenVerenigingsloket.Select(
                hoofdactiviteitVerenigingsloket => new VerenigingZoekDocument.Types.HoofdactiviteitVerenigingsloket
                {
                    JsonLdMetadata = CreateJsonLdMetadata(
                        JsonLdType.Hoofdactiviteit,
                        hoofdactiviteitVerenigingsloket.Code
                    ),
                    Code = hoofdactiviteitVerenigingsloket.Code,
                    Naam = hoofdactiviteitVerenigingsloket.Naam,
                }
            )
            .ToArray();

    public void Handle(EventEnvelope<WerkingsgebiedenWerdenNietBepaald> message, VerenigingZoekDocument document)
    {
        document.Werkingsgebieden = [];
    }

    public void Handle(EventEnvelope<WerkingsgebiedenWerdenBepaald> message, VerenigingZoekDocument updateDocument)
    {
        updateDocument.Werkingsgebieden = message
            .Data.Werkingsgebieden.Select(werkingsgebied => new VerenigingZoekDocument.Types.Werkingsgebied
            {
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Werkingsgebied, werkingsgebied.Code),
                Code = werkingsgebied.Code,
                Naam = werkingsgebied.Naam,
            })
            .ToArray();
    }

    public void Handle(EventEnvelope<WerkingsgebiedenWerdenGewijzigd> message, VerenigingZoekDocument document)
    {
        document.Werkingsgebieden = message
            .Data.Werkingsgebieden.Select(werkingsgebied => new VerenigingZoekDocument.Types.Werkingsgebied
            {
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Werkingsgebied, werkingsgebied.Code),
                Code = werkingsgebied.Code,
                Naam = werkingsgebied.Naam,
            })
            .ToArray();
    }

    public void Handle(EventEnvelope<WerkingsgebiedenWerdenNietVanToepassing> message, VerenigingZoekDocument document)
    {
        document.Werkingsgebieden =
        [
            new VerenigingZoekDocument.Types.Werkingsgebied
            {
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Werkingsgebied, Werkingsgebied.NietVanToepassing.Code),
                Code = Werkingsgebied.NietVanToepassing.Code,
                Naam = Werkingsgebied.NietVanToepassing.Naam,
            },
        ];
    }

    public void Handle(
        EventEnvelope<VerenigingWerdUitgeschrevenUitPubliekeDatastroom> message,
        VerenigingZoekDocument document
    )
    {
        document.IsUitgeschrevenUitPubliekeDatastroom = true;
    }

    public void Handle(
        EventEnvelope<VerenigingWerdIngeschrevenInPubliekeDatastroom> message,
        VerenigingZoekDocument document
    )
    {
        document.IsUitgeschrevenUitPubliekeDatastroom = false;
    }

    public void Handle(EventEnvelope<LocatieWerdToegevoegd> message, VerenigingZoekDocument document)
    {
        document.Locaties = document
            .Locaties.Append(Map(message.Data.Locatie, message.VCode))
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(EventEnvelope<LocatieWerdGewijzigd> message, VerenigingZoekDocument document)
    {
        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.Locatie.LocatieId)
            .Append(Map(message.Data.Locatie, message.VCode))
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(EventEnvelope<LocatieWerdVerwijderd> message, VerenigingZoekDocument document)
    {
        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.Locatie.LocatieId)
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(EventEnvelope<LidmaatschapWerdToegevoegd> message, VerenigingZoekDocument document)
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Append(Map(message.Data.Lidmaatschap, message.VCode))
            .OrderBy(x => x.LidmaatschapId)
            .ToArray();
    }

    public void Handle(EventEnvelope<LidmaatschapWerdGewijzigd> message, VerenigingZoekDocument document)
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Where(x => x.LidmaatschapId != message.Data.Lidmaatschap.LidmaatschapId)
            .Append(Map(message.Data.Lidmaatschap, message.VCode))
            .OrderBy(x => x.LidmaatschapId)
            .ToArray();
    }

    public void Handle(EventEnvelope<LidmaatschapWerdGeactiveerd> message, VerenigingZoekDocument document) =>
        WijzigLidmaatschapStatus(message.Data.LidmaatschapId, LidmaatschapStatus.Actief, document);

    public void Handle(EventEnvelope<LidmaatschapWerdVerlopen> message, VerenigingZoekDocument document) =>
        WijzigLidmaatschapStatus(message.Data.LidmaatschapId, LidmaatschapStatus.Verlopen, document);

    private static void WijzigLidmaatschapStatus(
        int lidmaatschapId,
        LidmaatschapStatus status,
        VerenigingZoekDocument document
    )
    {
        foreach (var lidmaatschap in document.Lidmaatschappen.Where(x => x.LidmaatschapId == lidmaatschapId))
            lidmaatschap.Status = status.Value;
    }

    public void Handle(EventEnvelope<LidmaatschapWerdVerwijderd> message, VerenigingZoekDocument document)
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Where(x => x.LidmaatschapId != message.Data.Lidmaatschap.LidmaatschapId)
            .OrderBy(x => x.LidmaatschapId)
            .ToArray();
    }

    private static VerenigingZoekDocument.Types.Locatie Map(Registratiedata.Locatie locatie, string vCode) =>
        new()
        {
            JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Locatie, vCode, locatie.LocatieId.ToString()),

            LocatieId = locatie.LocatieId,
            Locatietype = locatie.Locatietype,
            Naam = locatie.Naam,
            Adresvoorstelling = locatie.Adres.ToAdresString(),
            IsPrimair = locatie.IsPrimair,
            Postcode = locatie.Adres?.Postcode ?? string.Empty,
            Gemeente = locatie.Adres?.Gemeente ?? string.Empty,
        };

    private static VerenigingZoekDocument.Types.Lidmaatschap Map(
        Registratiedata.Lidmaatschap lidmaatschap,
        string vCode
    ) =>
        new()
        {
            JsonLdMetadata = CreateJsonLdMetadata(
                JsonLdType.Lidmaatschap,
                vCode,
                lidmaatschap.LidmaatschapId.ToString()
            ),

            LidmaatschapId = lidmaatschap.LidmaatschapId,
            AndereVereniging = lidmaatschap.AndereVereniging,
            DatumVan = lidmaatschap.DatumVan.FormatAsBelgianDate(),
            DatumTot = lidmaatschap.DatumTot.FormatAsBelgianDate(),
            Status = lidmaatschap.Status,
            Beschrijving = lidmaatschap.Beschrijving,
            Identificatie = lidmaatschap.Identificatie,
        };

    private static Doelgroep Map(Registratiedata.Doelgroep doelgroep, string vCode) =>
        new()
        {
            JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Doelgroep, vCode),
            Minimumleeftijd = doelgroep.Minimumleeftijd,
            Maximumleeftijd = doelgroep.Maximumleeftijd,
        };

    public void Handle(
        EventEnvelope<MaatschappelijkeZetelWerdOvergenomenUitKbo> message,
        VerenigingZoekDocument document
    )
    {
        document.Locaties = document
            .Locaties.Append(Map(message.Data.Locatie, message.VCode))
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(
        EventEnvelope<MaatschappelijkeZetelVolgensKBOWerdGewijzigd> message,
        VerenigingZoekDocument document
    )
    {
        var maatschappelijkeZetel = document.Locaties.Single(x => x.LocatieId == message.Data.LocatieId);

        maatschappelijkeZetel.JsonLdMetadata = CreateJsonLdMetadata(
            JsonLdType.Locatie,
            message.VCode,
            message.Data.LocatieId.ToString()
        );

        maatschappelijkeZetel.LocatieId = message.Data.LocatieId;
        maatschappelijkeZetel.Naam = message.Data.Naam;
        maatschappelijkeZetel.IsPrimair = message.Data.IsPrimair;

        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.LocatieId)
            .Append(maatschappelijkeZetel)
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(EventEnvelope<VerenigingWerdGestopt> message, VerenigingZoekDocument document)
    {
        document.Status = VerenigingStatus.Gestopt;
        document.Einddatum = message.Data.Einddatum.ToString(WellknownFormats.DateOnly);
    }

    public void Handle(EventEnvelope<VerenigingWerdGestoptInKBO> message, VerenigingZoekDocument document)
    {
        document.Status = VerenigingStatus.Gestopt;
        document.Einddatum = message.Data.Einddatum.ToString(WellknownFormats.DateOnly);
    }

    public void Handle(EventEnvelope<KBOStatusWerdGecorrigeerdNaarActief> message, VerenigingZoekDocument document)
    {
        document.Status = VerenigingStatus.Actief;
        document.Einddatum = null;
    }

    public void Handle(EventEnvelope<VerenigingWerdVerwijderd> message, VerenigingZoekDocument document)
    {
        document.IsVerwijderd = true;
    }

    public void Handle(EventEnvelope<NaamWerdGewijzigdInKbo> message, VerenigingZoekDocument document) =>
        document.Naam = message.Data.Naam;

    public void Handle(EventEnvelope<KorteNaamWerdGewijzigdInKbo> message, VerenigingZoekDocument document) =>
        document.KorteNaam = message.Data.KorteNaam;

    public void Handle(EventEnvelope<RechtsvormWerdGewijzigdInKBO> message, VerenigingZoekDocument document) =>
        document.Verenigingstype = new VerenigingZoekDocument.Types.VerenigingsType
        {
            Code = Verenigingstype.Parse(message.Data.Rechtsvorm).Code,
            Naam = Verenigingstype.Parse(message.Data.Rechtsvorm).Naam,
        };

    public void Handle(EventEnvelope<MaatschappelijkeZetelWerdGewijzigdInKbo> message, VerenigingZoekDocument document)
    {
        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.Locatie.LocatieId)
            .Append(Map(message.Data.Locatie, message.VCode))
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(
        EventEnvelope<MaatschappelijkeZetelWerdVerwijderdUitKbo> message,
        VerenigingZoekDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.Locatie.LocatieId)
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(EventEnvelope<AdresWerdOvergenomenUitAdressenregister> message, VerenigingZoekDocument document)
    {
        var locatie = document.Locaties.Single(x => x.LocatieId == message.Data.LocatieId);

        locatie.JsonLdMetadata = CreateJsonLdMetadata(
            JsonLdType.Locatie,
            message.VCode,
            message.Data.LocatieId.ToString()
        );

        locatie.LocatieId = message.Data.LocatieId;
        locatie.Adresvoorstelling = message.Data.Adres.ToAdresString();
        locatie.Gemeente = message.Data.Adres.Gemeente;
        locatie.Postcode = message.Data.Adres.Postcode;

        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.LocatieId)
            .Append(locatie)
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(EventEnvelope<AdresWerdGewijzigdInAdressenregister> message, VerenigingZoekDocument document)
    {
        var locatie = document.Locaties.Single(x => x.LocatieId == message.Data.LocatieId);

        locatie.JsonLdMetadata = CreateJsonLdMetadata(
            JsonLdType.Locatie,
            message.VCode,
            message.Data.LocatieId.ToString()
        );

        locatie.LocatieId = message.Data.LocatieId;
        locatie.Adresvoorstelling = message.Data.Adres.ToAdresString();
        locatie.Gemeente = message.Data.Adres.Gemeente;
        locatie.Postcode = message.Data.Adres.Postcode;

        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.LocatieId)
            .Append(locatie)
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

    public void Handle(
        EventEnvelope<LocatieDuplicaatWerdVerwijderdNaAdresMatch> message,
        VerenigingZoekDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(x => x.LocatieId != message.Data.VerwijderdeLocatieId)
            .OrderBy(x => x.LocatieId)
            .ToArray();
    }

#pragma warning disable CS0618
    /// <summary>
    ///     Neemt de overgenomen gegevens over op de authentieke vereniging.
    ///     Korte beschrijving, contactgegevens, vertegenwoordigers, bankrekeningnummers en erkenningen staan niet in
    ///     het zoekdocument.
    /// </summary>
    public void Handle(
        EventEnvelope<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> message,
        VerenigingZoekDocument document
    )
    {
        var overgenomen = message.Data.OvergenomenGegevens;
        var basisgegevens = overgenomen.Basisgegevens;

        if (basisgegevens.KorteNaam is not null)
            document.KorteNaam = basisgegevens.KorteNaam.NieuweWaarde;

        if (basisgegevens.Startdatum is not null)
            document.Startdatum = basisgegevens.Startdatum.NieuweWaarde.ToString(WellknownFormats.DateOnly);

        if (basisgegevens.Doelgroep is not null)
            document.Doelgroep = new Doelgroep
            {
                Minimumleeftijd = basisgegevens.Doelgroep.NieuweWaarde.Minimumleeftijd,
                Maximumleeftijd = basisgegevens.Doelgroep.NieuweWaarde.Maximumleeftijd,
                JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Doelgroep, message.VCode),
            };

        document.HoofdactiviteitenVerenigingsloket = document
            .HoofdactiviteitenVerenigingsloket.AddOrReplace(
                overgenomen.Hoofdactiviteiten.Select(
                    x => new VerenigingZoekDocument.Types.HoofdactiviteitVerenigingsloket
                    {
                        JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Hoofdactiviteit, x.NieuweWaarde.Code),
                        Code = x.NieuweWaarde.Code,
                        Naam = x.NieuweWaarde.Naam,
                    }
                ),
                h => h.Code
            )
            .ToArray();

        document.Werkingsgebieden = document
            .Werkingsgebieden.AddOrReplace(
                overgenomen.Werkingsgebieden.Select(x => new VerenigingZoekDocument.Types.Werkingsgebied
                {
                    JsonLdMetadata = CreateJsonLdMetadata(JsonLdType.Werkingsgebied, x.NieuweWaarde.Code),
                    Code = x.NieuweWaarde.Code,
                    Naam = x.NieuweWaarde.Naam,
                }),
                w => w.Code
            )
            .ToArray();

        document.Locaties = document
            .Locaties.AddOrReplace(
                overgenomen.Locaties.Select(x => Map(x.NieuweWaarde, message.VCode)),
                l => l.LocatieId
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.Lidmaatschappen = document
            .Lidmaatschappen.AddOrReplace(
                overgenomen.Lidmaatschappen.Select(x => Map(x.NieuweWaarde, message.VCode)),
                l => l.LidmaatschapId
            )
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();

        if (overgenomen.SubverenigingVan is not null)
        {
            var subverenigingVan = overgenomen.SubverenigingVan.NieuweWaarde;

            document.Verenigingssubtype = new VerenigingZoekDocument.Types.Verenigingssubtype
            {
                Code = VerenigingssubtypeCode.Subvereniging.Code,
                Naam = VerenigingssubtypeCode.Subvereniging.Naam,
            };

            document.SubverenigingVan = new VerenigingZoekDocument.Types.SubverenigingVan
            {
                AndereVereniging = subverenigingVan.AndereVereniging,
                Identificatie = subverenigingVan.Identificatie,
                Beschrijving = subverenigingVan.Beschrijving,
            };
        }
    }
#pragma warning restore CS0618

    public void Handle(EventEnvelope<VerenigingWerdGemarkeerdAlsDubbelVan> message, VerenigingZoekDocument document)
    {
        document.IsDubbel = true;
    }

    public void Handle(EventEnvelope<VerenigingAanvaarddeDubbeleVereniging> message, VerenigingZoekDocument document)
    {
        document.CorresponderendeVCodes = document
            .CorresponderendeVCodes.Append(message.Data.VCodeDubbeleVereniging)
            .ToArray();
    }

    public void Handle(
        EventEnvelope<MarkeringDubbeleVerengingWerdGecorrigeerd> message,
        VerenigingZoekDocument document
    )
    {
        document.IsDubbel = false;
    }

    public void Handle(
        EventEnvelope<VerenigingAanvaarddeCorrectieDubbeleVereniging> message,
        VerenigingZoekDocument document
    )
    {
        document.CorresponderendeVCodes = document
            .CorresponderendeVCodes.Where(x => x != message.Data.VCodeDubbeleVereniging)
            .ToArray();
    }

    public void Handle(
        EventEnvelope<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> message,
        VerenigingZoekDocument document
    )
    {
        document.IsDubbel = false;
    }

    public void Handle(
        EventEnvelope<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> message,
        VerenigingZoekDocument document
    )
    {
        document.Verenigingstype = new VerenigingZoekDocument.Types.VerenigingsType
        {
            Code = Verenigingstype.VZER.Code,
            Naam = Verenigingstype.VZER.Naam,
        };

        document.Verenigingssubtype = new VerenigingZoekDocument.Types.Verenigingssubtype
        {
            Code = string.Empty,
            Naam = string.Empty,
        };
    }

    public void Handle(
        EventEnvelope<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> message,
        VerenigingZoekDocument document
    )
    {
        document.Verenigingssubtype = new VerenigingZoekDocument.Types.Verenigingssubtype
        {
            Code = VerenigingssubtypeCode.FeitelijkeVereniging.Code,
            Naam = VerenigingssubtypeCode.FeitelijkeVereniging.Naam,
        };

        document.SubverenigingVan = null;
    }

    public void Handle(
        EventEnvelope<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event,
        VerenigingZoekDocument document
    )
    {
        document.Verenigingssubtype = new VerenigingZoekDocument.Types.Verenigingssubtype
        {
            Code = VerenigingssubtypeCode.Subvereniging.Code,
            Naam = VerenigingssubtypeCode.Subvereniging.Naam,
        };

        document.SubverenigingVan = new VerenigingZoekDocument.Types.SubverenigingVan
        {
            AndereVereniging = @event.Data.SubverenigingVan.AndereVereniging,
            Identificatie = @event.Data.SubverenigingVan.Identificatie,
            Beschrijving = @event.Data.SubverenigingVan.Beschrijving,
        };
    }

    public void Handle(
        EventEnvelope<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> message,
        VerenigingZoekDocument document
    )
    {
        document.Verenigingssubtype = new VerenigingZoekDocument.Types.Verenigingssubtype
        {
            Code = VerenigingssubtypeCode.NietBepaald.Code,
            Naam = VerenigingssubtypeCode.NietBepaald.Naam,
        };

        document.SubverenigingVan = null;
    }

    public void Handle(EventEnvelope<SubverenigingRelatieWerdGewijzigd> @event, VerenigingZoekDocument document)
    {
        document.SubverenigingVan!.AndereVereniging = @event.Data.AndereVereniging;
    }

    public void Handle(EventEnvelope<SubverenigingDetailsWerdenGewijzigd> @event, VerenigingZoekDocument document)
    {
        document.SubverenigingVan!.Identificatie = @event.Data.Identificatie;
        document.SubverenigingVan.Beschrijving = @event.Data.Beschrijving;
    }

    public void Handle(EventEnvelope<VerenigingWerdInStopzettingGeplaatst> @event, VerenigingZoekDocument document)
    {
        document.InStopzetting = true;
    }

    public void Handle(EventEnvelope<VerenigingWerdUitStopzettingGehaald> @event, VerenigingZoekDocument document)
    {
        document.InStopzetting = false;
    }

    public void Handle(
        EventEnvelope<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt> @event,
        VerenigingZoekDocument document
    )
    {
        document.InStopzetting = false;
    }

    public void Handle(
        EventEnvelope<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel> @event,
        VerenigingZoekDocument document
    )
    {
        document.InStopzetting = false;
    }

    public void Handle(EventEnvelope<VerenigingWerdErkend> @event, VerenigingZoekDocument document)
    {
        document.IsErkend = true;
    }

    public void Handle(EventEnvelope<VerenigingWerdNietLangerErkend> @event, VerenigingZoekDocument document)
    {
        document.IsErkend = false;
    }

    private static JsonLdMetadata CreateJsonLdMetadata(JsonLdType jsonLdType, params string[] values) =>
        new() { Id = jsonLdType.CreateWithIdValues(values), Type = jsonLdType.Type };

    public void Handle(EventEnvelope<GeotagsWerdenBepaald> message, VerenigingZoekDocument document)
    {
        document.Geotags = message
            .Data.Geotags.Select(x => new VerenigingZoekDocument.Types.Geotag(x.Identificiatie))
            .ToArray();
    }
}
