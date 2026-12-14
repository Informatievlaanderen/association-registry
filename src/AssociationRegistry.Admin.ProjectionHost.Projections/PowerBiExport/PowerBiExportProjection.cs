namespace AssociationRegistry.Admin.ProjectionHost.Projections.PowerBiExport;

using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Erkenningen;
using DecentraalBeheer.Vereniging.Mappers;
using Detail;
using Events;
using Formats;
using Framework;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten.Events.Aggregation;
using Schema.PowerBiExport;
using Contactgegeven = Schema.PowerBiExport.Contactgegeven;
using Doelgroep = Schema.PowerBiExport.Doelgroep;
using Erkenning = Schema.PowerBiExport.Erkenning;
using GegevensInitiator = Schema.PowerBiExport.GegevensInitiator;
using HoofdactiviteitVerenigingsloket = Schema.PowerBiExport.HoofdactiviteitVerenigingsloket;
using IEvent = JasperFx.Events.IEvent;
using IpdcProduct = Schema.PowerBiExport.IpdcProduct;
using Lidmaatschap = Schema.PowerBiExport.Lidmaatschap;
using VerenigingStatus = Schema.Constants.VerenigingStatus;
using Verenigingstype = Schema.PowerBiExport.Verenigingstype;
using Werkingsgebied = Schema.PowerBiExport.Werkingsgebied;

public partial class PowerBiExportProjection : SingleStreamProjection<PowerBiExportDocument, string>
{
    public const string StatusVerwijderd = "Verwijderd";
    public static readonly ShardName ShardName = new("beheer.postgres.powerbi.export");

    public PowerBiExportProjection()
    {
        Name = ShardName.Name;
        DeleteEvent<Archived>();
    }

    private static void UpdateHistoriek(PowerBiExportDocument document, IEvent @event) =>
        document.Historiek = document.Historiek.Append(Gebeurtenis.FromEvent(@event)).ToArray();

    public PowerBiExportDocument Create(
        IEvent<FeitelijkeVerenigingWerdGeregistreerd> feitelijkeVerenigingWerdGeregistreerd
    )
    {
        var document = new PowerBiExportDocument
        {
            VCode = feitelijkeVerenigingWerdGeregistreerd.Data.VCode,
            Verenigingstype = PowerBiExportMapper.MapVerenigingstype(
                DecentraalBeheer.Vereniging.Verenigingstype.FeitelijkeVereniging
            ),
            Naam = feitelijkeVerenigingWerdGeregistreerd.Data.Naam,
            KorteNaam = feitelijkeVerenigingWerdGeregistreerd.Data.KorteNaam,
            KorteBeschrijving = feitelijkeVerenigingWerdGeregistreerd.Data.KorteBeschrijving,
            Startdatum = feitelijkeVerenigingWerdGeregistreerd.Data.Startdatum?.ToString(WellknownFormats.DateOnly),
            Doelgroep = PowerBiExportMapper.MapDoelgroep(
                feitelijkeVerenigingWerdGeregistreerd.Data.Doelgroep,
                feitelijkeVerenigingWerdGeregistreerd.Data.VCode
            ),
            Status = VerenigingStatus.Actief,
            IsUitgeschrevenUitPubliekeDatastroom = feitelijkeVerenigingWerdGeregistreerd
                .Data
                .IsUitgeschrevenUitPubliekeDatastroom,
            Contactgegevens = feitelijkeVerenigingWerdGeregistreerd
                .Data.Contactgegevens.Select(c =>
                    PowerBiExportMapper.MapContactgegeven(
                        c,
                        feitelijkeVerenigingWerdGeregistreerd.Data.Bron,
                        feitelijkeVerenigingWerdGeregistreerd.Data.VCode
                    )
                )
                .ToArray(),
            Locaties = feitelijkeVerenigingWerdGeregistreerd
                .Data.Locaties.Select(loc =>
                    PowerBiExportMapper.MapLocatie(
                        loc,
                        feitelijkeVerenigingWerdGeregistreerd.Data.Bron,
                        feitelijkeVerenigingWerdGeregistreerd.Data.VCode
                    )
                )
                .ToArray(),
            AantalVertegenwoordigers = feitelijkeVerenigingWerdGeregistreerd.Data.Vertegenwoordigers.Length,
            HoofdactiviteitenVerenigingsloket = feitelijkeVerenigingWerdGeregistreerd
                .Data.HoofdactiviteitenVerenigingsloket.Select(x => new HoofdactiviteitVerenigingsloket
                {
                    Code = x.Code,
                    Naam = x.Naam,
                })
                .ToArray(),
            Werkingsgebieden = [],
            Bankrekeningnummers = [],
            Erkenningen = [],
            Bron = feitelijkeVerenigingWerdGeregistreerd.Data.Bron,
            DatumLaatsteAanpassing = feitelijkeVerenigingWerdGeregistreerd
                .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
                .ConvertAndFormatToBelgianDate(),
        };

        UpdateHistoriek(document, feitelijkeVerenigingWerdGeregistreerd);

        return document;
    }

    public PowerBiExportDocument Create(IEvent<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> @event)
    {
        var document = new PowerBiExportDocument
        {
            VCode = @event.Data.VCode,
            Verenigingstype = PowerBiExportMapper.MapVerenigingstype(DecentraalBeheer.Vereniging.Verenigingstype.VZER),
            Verenigingssubtype = VerenigingssubtypeCode.Default.Map<Verenigingssubtype>(),
            Naam = @event.Data.Naam,
            KorteNaam = @event.Data.KorteNaam,
            KorteBeschrijving = @event.Data.KorteBeschrijving,
            Startdatum = @event.Data.Startdatum?.ToString(WellknownFormats.DateOnly),
            Doelgroep = PowerBiExportMapper.MapDoelgroep(@event.Data.Doelgroep, @event.Data.VCode),
            Status = VerenigingStatus.Actief,
            IsUitgeschrevenUitPubliekeDatastroom = @event.Data.IsUitgeschrevenUitPubliekeDatastroom,
            Contactgegevens = @event
                .Data.Contactgegevens.Select(c =>
                    PowerBiExportMapper.MapContactgegeven(c, @event.Data.Bron, @event.Data.VCode)
                )
                .ToArray(),
            Locaties = @event
                .Data.Locaties.Select(loc => PowerBiExportMapper.MapLocatie(loc, @event.Data.Bron, @event.Data.VCode))
                .ToArray(),
            AantalVertegenwoordigers = @event.Data.Vertegenwoordigers.Length,
            HoofdactiviteitenVerenigingsloket = @event
                .Data.HoofdactiviteitenVerenigingsloket.Select(x => new HoofdactiviteitVerenigingsloket
                {
                    Code = x.Code,
                    Naam = x.Naam,
                })
                .ToArray(),
            Werkingsgebieden = [],
            Bankrekeningnummers = @event
                .Data.Bankrekeningnummers.Select(b =>
                    PowerBiExportMapper.MapBankrekeningnummer(b.BankrekeningnummerId, b.Doel, [], @event.Data.Bron)
                )
                .ToArray(),
            Bron = @event.Data.Bron,
            DatumLaatsteAanpassing = @event
                .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
                .ConvertAndFormatToBelgianDate(),
            DuplicatieInfo = @event.Data.DuplicatieInfo is null
                ? new DuplicatieInfo(BevestigdNaDuplicatie: null, string.Empty)
                : new DuplicatieInfo(
                    @event.Data.DuplicatieInfo.BevestigdNaDuplicatie,
                    @event.Data.DuplicatieInfo.Bevestigingstoken
                ),
            Erkenningen = [],
        };

        UpdateHistoriek(document, @event);

        return document;
    }

    public PowerBiExportDocument Create(
        IEvent<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd> verenigingMetRechtspersoonlijkheidWerdGeregistreerd
    )
    {
        var document = new PowerBiExportDocument
        {
            VCode = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.VCode,
            Verenigingstype = new Verenigingstype
            {
                Code = DecentraalBeheer
                    .Vereniging.Verenigingstype.Parse(
                        verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Rechtsvorm
                    )
                    .Code,
                Naam = DecentraalBeheer
                    .Vereniging.Verenigingstype.Parse(
                        verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Rechtsvorm
                    )
                    .Naam,
            },
            Naam = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Naam,
            Roepnaam = string.Empty,
            KorteNaam = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.KorteNaam,
            KorteBeschrijving = string.Empty,
            Startdatum = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Startdatum?.ToString(
                WellknownFormats.DateOnly
            ),
            Doelgroep = new Doelgroep
            {
                Minimumleeftijd = DecentraalBeheer.Vereniging.Doelgroep.StandaardMinimumleeftijd,
                Maximumleeftijd = DecentraalBeheer.Vereniging.Doelgroep.StandaardMaximumleeftijd,
            },
            Rechtsvorm = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Rechtsvorm,
            Status = VerenigingStatus.Actief,
            IsUitgeschrevenUitPubliekeDatastroom = false,
            Contactgegevens = [],
            Locaties = [],
            HoofdactiviteitenVerenigingsloket = [],
            Werkingsgebieden = [],
            Bankrekeningnummers = [],
            Bron = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.Bron,
            KboNummer = verenigingMetRechtspersoonlijkheidWerdGeregistreerd.Data.KboNummer,
            DatumLaatsteAanpassing = verenigingMetRechtspersoonlijkheidWerdGeregistreerd
                .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
                .ConvertAndFormatToBelgianDate(),
            Erkenningen = [],
        };

        UpdateHistoriek(document, verenigingMetRechtspersoonlijkheidWerdGeregistreerd);

        return document;
    }

    public void Apply(IEvent<NaamWerdGewijzigd> naamWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Naam = naamWerdGewijzigd.Data.Naam;

        document.DatumLaatsteAanpassing = naamWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, naamWerdGewijzigd);
    }

    public void Apply(IEvent<KorteNaamWerdGewijzigd> korteNaamWerdGewijzigd, PowerBiExportDocument document)
    {
        document.KorteNaam = korteNaamWerdGewijzigd.Data.KorteNaam;

        document.DatumLaatsteAanpassing = korteNaamWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, korteNaamWerdGewijzigd);
    }

    public void Apply(IEvent<RoepnaamWerdGewijzigd> roepnaamWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Roepnaam = roepnaamWerdGewijzigd.Data.Roepnaam;

        document.DatumLaatsteAanpassing = roepnaamWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, roepnaamWerdGewijzigd);
    }

    public void Apply(
        IEvent<KorteBeschrijvingWerdGewijzigd> korteBeschrijvingWerdGewijzigd,
        PowerBiExportDocument document
    )
    {
        document.KorteBeschrijving = korteBeschrijvingWerdGewijzigd.Data.KorteBeschrijving;

        document.DatumLaatsteAanpassing = korteBeschrijvingWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, korteBeschrijvingWerdGewijzigd);
    }

    public void Apply(IEvent<StartdatumWerdGewijzigd> startdatumWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Startdatum = !string.IsNullOrEmpty(startdatumWerdGewijzigd.Data.Startdatum?.ToString())
            ? startdatumWerdGewijzigd.Data.Startdatum?.ToString(WellknownFormats.DateOnly)
            : null;

        document.DatumLaatsteAanpassing = startdatumWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, startdatumWerdGewijzigd);
    }

    public void Apply(IEvent<StartdatumWerdGewijzigdInKbo> startdatumWerdGewijzigdInKbo, PowerBiExportDocument document)
    {
        document.Startdatum = !string.IsNullOrEmpty(startdatumWerdGewijzigdInKbo.Data.Startdatum?.ToString())
            ? startdatumWerdGewijzigdInKbo.Data.Startdatum?.ToString(WellknownFormats.DateOnly)
            : null;

        document.DatumLaatsteAanpassing = startdatumWerdGewijzigdInKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, startdatumWerdGewijzigdInKbo);
    }

    public void Apply(IEvent<DoelgroepWerdGewijzigd> doelgroepWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Doelgroep = new Doelgroep
        {
            Minimumleeftijd = doelgroepWerdGewijzigd.Data.Doelgroep.Minimumleeftijd,
            Maximumleeftijd = doelgroepWerdGewijzigd.Data.Doelgroep.Maximumleeftijd,
        };

        document.DatumLaatsteAanpassing = doelgroepWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, doelgroepWerdGewijzigd);
    }

    public void Apply(IEvent<ContactgegevenWerdToegevoegd> contactgegevenWerdToegevoegd, PowerBiExportDocument document)
    {
        document.Contactgegevens = document
            .Contactgegevens.Append(
                new Contactgegeven
                {
                    ContactgegevenId = contactgegevenWerdToegevoegd.Data.ContactgegevenId,
                    Contactgegeventype = contactgegevenWerdToegevoegd.Data.Contactgegeventype,
                    Waarde = contactgegevenWerdToegevoegd.Data.Waarde,
                    Beschrijving = contactgegevenWerdToegevoegd.Data.Beschrijving,
                    Bron = contactgegevenWerdToegevoegd.Data.Bron,
                    IsPrimair = contactgegevenWerdToegevoegd.Data.IsPrimair,
                }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenWerdToegevoegd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenWerdToegevoegd);
    }

    public void Apply(IEvent<ContactgegevenWerdGewijzigd> contactgegevenWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Contactgegevens = document
            .Contactgegevens.UpdateSingle(
                identityFunc: c => c.ContactgegevenId == contactgegevenWerdGewijzigd.Data.ContactgegevenId,
                update: c =>
                    c with
                    {
                        Waarde = contactgegevenWerdGewijzigd.Data.Waarde,
                        Beschrijving = contactgegevenWerdGewijzigd.Data.Beschrijving,
                        IsPrimair = contactgegevenWerdGewijzigd.Data.IsPrimair,
                    }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenWerdGewijzigd);
    }

    public void Apply(IEvent<ContactgegevenWerdVerwijderd> contactgegevenWerdVerwijderd, PowerBiExportDocument document)
    {
        document.Contactgegevens = document
            .Contactgegevens.Where(c => c.ContactgegevenId != contactgegevenWerdVerwijderd.Data.ContactgegevenId)
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenWerdVerwijderd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenWerdVerwijderd);
    }

    public void Apply(
        IEvent<HoofdactiviteitenVerenigingsloketWerdenGewijzigd> hoofdactiviteitenVerenigingsloketWerdenGewijzigd,
        PowerBiExportDocument document
    )
    {
        document.HoofdactiviteitenVerenigingsloket = hoofdactiviteitenVerenigingsloketWerdenGewijzigd
            .Data.HoofdactiviteitenVerenigingsloket.Select(x => new HoofdactiviteitVerenigingsloket
            {
                Code = x.Code,
                Naam = x.Naam,
            })
            .ToArray();

        document.DatumLaatsteAanpassing = hoofdactiviteitenVerenigingsloketWerdenGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, hoofdactiviteitenVerenigingsloketWerdenGewijzigd);
    }

    public void Apply(
        IEvent<VertegenwoordigerWerdToegevoegd> vertegenwoordigerWerdToegevoegd,
        PowerBiExportDocument document
    )
    {
        ++document.AantalVertegenwoordigers;

        document.DatumLaatsteAanpassing = vertegenwoordigerWerdToegevoegd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, vertegenwoordigerWerdToegevoegd);
    }

    public void Apply(IEvent<VertegenwoordigerWerdGewijzigd> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<VertegenwoordigerWerdVerwijderd> vertegenwoordigerWerdVerwijderd,
        PowerBiExportDocument document
    )
    {
        --document.AantalVertegenwoordigers;

        document.DatumLaatsteAanpassing = vertegenwoordigerWerdVerwijderd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, vertegenwoordigerWerdVerwijderd);
    }

    public void Apply(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden> vertegenwoordigerWerdVerwijderd,
        PowerBiExportDocument document
    )
    {
        --document.AantalVertegenwoordigers;

        document.DatumLaatsteAanpassing = vertegenwoordigerWerdVerwijderd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, vertegenwoordigerWerdVerwijderd);
    }

    public void Apply(IEvent<KszSyncHeeftVertegenwoordigerBevestigd> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsNietGekend> vertegenwoordigerWerdVerwijderd,
        PowerBiExportDocument document
    )
    {
        --document.AantalVertegenwoordigers;

        document.DatumLaatsteAanpassing = vertegenwoordigerWerdVerwijderd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, vertegenwoordigerWerdVerwijderd);
    }

    public void Apply(
        IEvent<VerenigingWerdUitgeschrevenUitPubliekeDatastroom> verenigingWerdUitgeschrevenUitPubliekeDatastroom,
        PowerBiExportDocument document
    )
    {
        document.IsUitgeschrevenUitPubliekeDatastroom = true;

        document.DatumLaatsteAanpassing = verenigingWerdUitgeschrevenUitPubliekeDatastroom
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, verenigingWerdUitgeschrevenUitPubliekeDatastroom);
    }

    public void Apply(
        IEvent<VerenigingWerdIngeschrevenInPubliekeDatastroom> verenigingWerdToegevoegdAanPubliekeDatastroom,
        PowerBiExportDocument document
    )
    {
        document.IsUitgeschrevenUitPubliekeDatastroom = false;

        document.DatumLaatsteAanpassing = verenigingWerdToegevoegdAanPubliekeDatastroom
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, verenigingWerdToegevoegdAanPubliekeDatastroom);
    }

    public void Apply(IEvent<LocatieWerdToegevoegd> locatieWerdToegevoegd, PowerBiExportDocument document)
    {
        document.Locaties = document
            .Locaties.Append(
                PowerBiExportMapper.MapLocatie(
                    locatieWerdToegevoegd.Data.Locatie,
                    locatieWerdToegevoegd.Data.Bron,
                    document.VCode
                )
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = locatieWerdToegevoegd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, locatieWerdToegevoegd);
    }

    public void Apply(IEvent<LocatieWerdGewijzigd> locatieWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == locatieWerdGewijzigd.Data.Locatie.LocatieId,
                update: l =>
                    l with
                    {
                        IsPrimair = locatieWerdGewijzigd.Data.Locatie.IsPrimair,
                        Locatietype = locatieWerdGewijzigd.Data.Locatie.Locatietype,
                        Naam = locatieWerdGewijzigd.Data.Locatie.Naam,
                        Adres = PowerBiExportMapper.MapAdres(
                            locatieWerdGewijzigd.Data.Locatie.Adres,
                            document.VCode,
                            l.LocatieId
                        ),
                        Adresvoorstelling = locatieWerdGewijzigd.Data.Locatie.Adres.ToAdresString(),
                        AdresId = PowerBiExportMapper.MapAdresId(locatieWerdGewijzigd.Data.Locatie.AdresId),
                        VerwijstNaar = PowerBiExportMapper.MapAdresVerwijzing(
                            locatieWerdGewijzigd.Data.Locatie.AdresId
                        ),
                    }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = locatieWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, locatieWerdGewijzigd);
    }

    public void Apply(IEvent<LocatieWerdVerwijderd> locatieWerdVerwijderd, PowerBiExportDocument document)
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != locatieWerdVerwijderd.Data.Locatie.LocatieId)
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = locatieWerdVerwijderd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, locatieWerdVerwijderd);
    }

    public void Apply(
        IEvent<MaatschappelijkeZetelWerdOvergenomenUitKbo> maatschappelijkeZetelWerdOvergenomenUitKbo,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.Append(
                PowerBiExportMapper.MapLocatie(
                    maatschappelijkeZetelWerdOvergenomenUitKbo.Data.Locatie,
                    maatschappelijkeZetelWerdOvergenomenUitKbo.Data.Bron,
                    document.VCode
                )
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = maatschappelijkeZetelWerdOvergenomenUitKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, maatschappelijkeZetelWerdOvergenomenUitKbo);
    }

    public void Apply(
        IEvent<MaatschappelijkeZetelVolgensKBOWerdGewijzigd> maatschappelijkeZetelVolgensKboWerdGewijzigd,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == maatschappelijkeZetelVolgensKboWerdGewijzigd.Data.LocatieId,
                update: l =>
                    l with
                    {
                        IsPrimair = maatschappelijkeZetelVolgensKboWerdGewijzigd.Data.IsPrimair,
                        Naam = maatschappelijkeZetelVolgensKboWerdGewijzigd.Data.Naam,
                    }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = maatschappelijkeZetelVolgensKboWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, maatschappelijkeZetelVolgensKboWerdGewijzigd);
    }

    public void Apply(
        IEvent<ContactgegevenWerdOvergenomenUitKBO> contactgegevenWerdToegevoegd,
        PowerBiExportDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.Append(
                new Contactgegeven
                {
                    ContactgegevenId = contactgegevenWerdToegevoegd.Data.ContactgegevenId,
                    Contactgegeventype = contactgegevenWerdToegevoegd.Data.Contactgegeventype,
                    Beschrijving = string.Empty,
                    Waarde = contactgegevenWerdToegevoegd.Data.Waarde,
                    Bron = contactgegevenWerdToegevoegd.Data.Bron,
                }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenWerdToegevoegd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenWerdToegevoegd);
    }

    public void Apply(
        IEvent<KBOStatusWerdGecorrigeerdNaarActief> statusWerdGecorrigeerd,
        PowerBiExportDocument document
    )
    {
        document.Status = VerenigingStatus.Actief;
        document.Einddatum = null;

        document.DatumLaatsteAanpassing = statusWerdGecorrigeerd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, statusWerdGecorrigeerd);
    }

    public void Apply(
        IEvent<ContactgegevenUitKBOWerdGewijzigd> contactgegevenUitKboWerdGewijzigd,
        PowerBiExportDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.UpdateSingle(
                identityFunc: c => c.ContactgegevenId == contactgegevenUitKboWerdGewijzigd.Data.ContactgegevenId,
                update: contactgegeven =>
                    contactgegeven with
                    {
                        IsPrimair = contactgegevenUitKboWerdGewijzigd.Data.IsPrimair,
                        Beschrijving = contactgegevenUitKboWerdGewijzigd.Data.Beschrijving,
                    }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenUitKboWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenUitKboWerdGewijzigd);
    }

    public void Apply(IEvent<VerenigingWerdGestopt> verenigingWerdGestopt, PowerBiExportDocument document)
    {
        document.Status = VerenigingStatus.Gestopt;
        document.Einddatum = verenigingWerdGestopt.Data.Einddatum.ToString(WellknownFormats.DateOnly);

        document.DatumLaatsteAanpassing = verenigingWerdGestopt
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, verenigingWerdGestopt);
    }

    public void Apply(IEvent<VerenigingWerdGestoptInKBO> verenigingWerdGestoptInKbo, PowerBiExportDocument document)
    {
        document.Status = VerenigingStatus.Gestopt;
        document.Einddatum = verenigingWerdGestoptInKbo.Data.Einddatum.ToString(WellknownFormats.DateOnly);

        document.DatumLaatsteAanpassing = verenigingWerdGestoptInKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, verenigingWerdGestoptInKbo);
    }

    public void Apply(IEvent<EinddatumWerdGewijzigd> einddatumWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Einddatum = einddatumWerdGewijzigd.Data.Einddatum.ToString(WellknownFormats.DateOnly);

        document.DatumLaatsteAanpassing = einddatumWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, einddatumWerdGewijzigd);
    }

    public void Apply(
        IEvent<VertegenwoordigerWerdOvergenomenUitKBO> vertegenwoordigerWerdOvergenomenUitKbo,
        PowerBiExportDocument document
    )
    {
        ++document.AantalVertegenwoordigers;

        document.DatumLaatsteAanpassing = vertegenwoordigerWerdOvergenomenUitKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, vertegenwoordigerWerdOvergenomenUitKbo);
    }

    public void Apply(IEvent<VertegenwoordigerWerdToegevoegdVanuitKBO> @event, PowerBiExportDocument document)
    {
        ++document.AantalVertegenwoordigers;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VertegenwoordigerWerdGewijzigdInKBO> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VertegenwoordigerWerdVerwijderdUitKBO> @event, PowerBiExportDocument document)
    {
        --document.AantalVertegenwoordigers;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<NaamWerdGewijzigdInKbo> naamWerdGewijzigdInKbo, PowerBiExportDocument document)
    {
        document.Naam = naamWerdGewijzigdInKbo.Data.Naam;

        document.DatumLaatsteAanpassing = naamWerdGewijzigdInKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, naamWerdGewijzigdInKbo);
    }

    public void Apply(IEvent<KorteNaamWerdGewijzigdInKbo> korteNaamWerdGewijzigdInKbo, PowerBiExportDocument document)
    {
        document.KorteNaam = korteNaamWerdGewijzigdInKbo.Data.KorteNaam;

        document.DatumLaatsteAanpassing = korteNaamWerdGewijzigdInKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, korteNaamWerdGewijzigdInKbo);
    }

    public void Apply(
        IEvent<ContactgegevenWerdGewijzigdInKbo> contactgegevenWerdGewijzigdUitKbo,
        PowerBiExportDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.UpdateSingle(
                identityFunc: c => c.ContactgegevenId == contactgegevenWerdGewijzigdUitKbo.Data.ContactgegevenId,
                update: contactgegeven => contactgegeven with { Waarde = contactgegevenWerdGewijzigdUitKbo.Data.Waarde }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenWerdGewijzigdUitKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenWerdGewijzigdUitKbo);
    }

    public void Apply(
        IEvent<ContactgegevenWerdVerwijderdUitKBO> contactgegevenWerdVerwijderdUitKbo,
        PowerBiExportDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.Where(c => c.ContactgegevenId != contactgegevenWerdVerwijderdUitKbo.Data.ContactgegevenId)
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenWerdVerwijderdUitKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenWerdVerwijderdUitKbo);
    }

    public void Apply(
        IEvent<ContactgegevenWerdInBeheerGenomenDoorKbo> contactgegevenWerdInBeheerGenomenDoorKbo,
        PowerBiExportDocument document
    )
    {
        document.Contactgegevens = document
            .Contactgegevens.UpdateSingle(
                identityFunc: c => c.ContactgegevenId == contactgegevenWerdInBeheerGenomenDoorKbo.Data.ContactgegevenId,
                update: c => c with { Bron = contactgegevenWerdInBeheerGenomenDoorKbo.Data.Bron }
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.DatumLaatsteAanpassing = contactgegevenWerdInBeheerGenomenDoorKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, contactgegevenWerdInBeheerGenomenDoorKbo);
    }

    public void Apply(
        IEvent<MaatschappelijkeZetelWerdGewijzigdInKbo> maatschappelijkeZetelWerdGewijzigdInKbo,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == maatschappelijkeZetelWerdGewijzigdInKbo.Data.Locatie.LocatieId,
                update: l =>
                    l with
                    {
                        Adres = PowerBiExportMapper.MapAdres(
                            maatschappelijkeZetelWerdGewijzigdInKbo.Data.Locatie.Adres,
                            document.VCode,
                            l.LocatieId
                        ),
                        Adresvoorstelling = maatschappelijkeZetelWerdGewijzigdInKbo.Data.Locatie.Adres.ToAdresString(),
                        AdresId = PowerBiExportMapper.MapAdresId(
                            maatschappelijkeZetelWerdGewijzigdInKbo.Data.Locatie.AdresId
                        ),
                        VerwijstNaar = PowerBiExportMapper.MapAdresVerwijzing(
                            maatschappelijkeZetelWerdGewijzigdInKbo.Data.Locatie.AdresId
                        ),
                    }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = maatschappelijkeZetelWerdGewijzigdInKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, maatschappelijkeZetelWerdGewijzigdInKbo);
    }

    public void Apply(
        IEvent<MaatschappelijkeZetelWerdVerwijderdUitKbo> maatschappelijkeZetelWerdVerwijderdUitKbo,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != maatschappelijkeZetelWerdVerwijderdUitKbo.Data.Locatie.LocatieId)
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = maatschappelijkeZetelWerdVerwijderdUitKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, maatschappelijkeZetelWerdVerwijderdUitKbo);
    }

    public void Apply(
        IEvent<AdresWerdOvergenomenUitAdressenregister> adresWerdOvergenomenUitAdressenregister,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == adresWerdOvergenomenUitAdressenregister.Data.LocatieId,
                update: l =>
                    l with
                    {
                        Adres = PowerBiExportMapper.MapAdres(
                            adresWerdOvergenomenUitAdressenregister.Data.Adres,
                            document.VCode,
                            l.LocatieId
                        ),
                        Adresvoorstelling = adresWerdOvergenomenUitAdressenregister.Data.Adres.ToAdresString(),
                        AdresId = PowerBiExportMapper.MapAdresId(adresWerdOvergenomenUitAdressenregister.Data.AdresId),
                        VerwijstNaar = PowerBiExportMapper.MapAdresVerwijzing(
                            adresWerdOvergenomenUitAdressenregister.Data.AdresId
                        ),
                    }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = adresWerdOvergenomenUitAdressenregister
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, adresWerdOvergenomenUitAdressenregister);
    }

    public void Apply(
        IEvent<AdresWerdGewijzigdInAdressenregister> adresWerdGewijzigdInAdressenregister,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == adresWerdGewijzigdInAdressenregister.Data.LocatieId,
                update: l =>
                    l with
                    {
                        Adres = PowerBiExportMapper.MapAdres(
                            adresWerdGewijzigdInAdressenregister.Data.Adres,
                            document.VCode,
                            l.LocatieId
                        ),
                        Adresvoorstelling = adresWerdGewijzigdInAdressenregister.Data.Adres.ToAdresString(),
                        AdresId = PowerBiExportMapper.MapAdresId(adresWerdGewijzigdInAdressenregister.Data.AdresId),
                        VerwijstNaar = PowerBiExportMapper.MapAdresVerwijzing(
                            adresWerdGewijzigdInAdressenregister.Data.AdresId
                        ),
                    }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = adresWerdGewijzigdInAdressenregister
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, adresWerdGewijzigdInAdressenregister);
    }

    public void Apply(IEvent<RechtsvormWerdGewijzigdInKBO> rechtsvormWerdGewijzigdInKbo, PowerBiExportDocument document)
    {
        document.Verenigingstype = new Verenigingstype
        {
            Code = DecentraalBeheer.Vereniging.Verenigingstype.Parse(rechtsvormWerdGewijzigdInKbo.Data.Rechtsvorm).Code,
            Naam = DecentraalBeheer.Vereniging.Verenigingstype.Parse(rechtsvormWerdGewijzigdInKbo.Data.Rechtsvorm).Naam,
        };

        document.Rechtsvorm = rechtsvormWerdGewijzigdInKbo.Data.Rechtsvorm;

        document.DatumLaatsteAanpassing = rechtsvormWerdGewijzigdInKbo
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, rechtsvormWerdGewijzigdInKbo);
    }

    public void Apply(
        IEvent<AdresWerdNietGevondenInAdressenregister> adresWerdNietGevondenInAdressenregister,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == adresWerdNietGevondenInAdressenregister.Data.LocatieId,
                update: l => l with { AdresId = null, VerwijstNaar = null }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = adresWerdNietGevondenInAdressenregister
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, adresWerdNietGevondenInAdressenregister);
    }

    public void Apply(
        IEvent<AdresNietUniekInAdressenregister> adresNietUniekInAdressenregister,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == adresNietUniekInAdressenregister.Data.LocatieId,
                update: l => l with { AdresId = null, VerwijstNaar = null }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = adresNietUniekInAdressenregister
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, adresNietUniekInAdressenregister);
    }

    public void Apply(
        IEvent<AdresKonNietOvergenomenWordenUitAdressenregister> adresKonNietOvergenomenWordenUitAdressenregister,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingleOrNothing(
                identityFunc: l => l.LocatieId == adresKonNietOvergenomenWordenUitAdressenregister.Data.LocatieId,
                update: l => l with { AdresId = null, VerwijstNaar = null }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = adresKonNietOvergenomenWordenUitAdressenregister
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, adresKonNietOvergenomenWordenUitAdressenregister);
    }

    public void Apply(
        IEvent<AdresWerdOntkoppeldVanAdressenregister> adresWerdOntkoppeldVanAdressenregister,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.UpdateSingle(
                identityFunc: l => l.LocatieId == adresWerdOntkoppeldVanAdressenregister.Data.LocatieId,
                update: l => l with { AdresId = null, VerwijstNaar = null }
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = adresWerdOntkoppeldVanAdressenregister
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, adresWerdOntkoppeldVanAdressenregister);
    }

    public void Apply(
        IEvent<LocatieDuplicaatWerdVerwijderdNaAdresMatch> locatieDuplicaatWerdVerwijderdNaAdresMatch,
        PowerBiExportDocument document
    )
    {
        document.Locaties = document
            .Locaties.Where(l => l.LocatieId != locatieDuplicaatWerdVerwijderdNaAdresMatch.Data.VerwijderdeLocatieId)
            .OrderBy(l => l.LocatieId)
            .ToArray();

        document.DatumLaatsteAanpassing = locatieDuplicaatWerdVerwijderdNaAdresMatch
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, locatieDuplicaatWerdVerwijderdNaAdresMatch);
    }

    public void Apply(IEvent<VerenigingWerdVerwijderd> verenigingWerdVerwijderd, PowerBiExportDocument document)
    {
        document.Status = StatusVerwijderd;

        document.DatumLaatsteAanpassing = verenigingWerdVerwijderd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, verenigingWerdVerwijderd);
    }

    public void Apply(
        IEvent<WerkingsgebiedenWerdenNietBepaald> werkingsgebiedenWerdenNietBepaald,
        PowerBiExportDocument document
    )
    {
        document.Werkingsgebieden = [];

        document.DatumLaatsteAanpassing = werkingsgebiedenWerdenNietBepaald
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, werkingsgebiedenWerdenNietBepaald);
    }

    public void Apply(
        IEvent<WerkingsgebiedenWerdenBepaald> werkingsgebiedenWerdenBepaald,
        PowerBiExportDocument document
    )
    {
        document.Werkingsgebieden = werkingsgebiedenWerdenBepaald
            .Data.Werkingsgebieden.Select(x => new Werkingsgebied { Code = x.Code, Naam = x.Naam })
            .ToArray();

        document.DatumLaatsteAanpassing = werkingsgebiedenWerdenBepaald
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, werkingsgebiedenWerdenBepaald);
    }

    public void Apply(
        IEvent<WerkingsgebiedenWerdenGewijzigd> werkingsgebiedenWerdenGewijzigd,
        PowerBiExportDocument document
    )
    {
        document.Werkingsgebieden = werkingsgebiedenWerdenGewijzigd
            .Data.Werkingsgebieden.Select(x => new Werkingsgebied { Code = x.Code, Naam = x.Naam })
            .ToArray();

        document.DatumLaatsteAanpassing = werkingsgebiedenWerdenGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, werkingsgebiedenWerdenGewijzigd);
    }

    public void Apply(
        IEvent<WerkingsgebiedenWerdenNietVanToepassing> werkingsgebiedenWerdenNietVanToepassing,
        PowerBiExportDocument document
    )
    {
        document.Werkingsgebieden =
        [
            new Werkingsgebied
            {
                Code = DecentraalBeheer.Vereniging.Werkingsgebied.NietVanToepassing.Code,
                Naam = DecentraalBeheer.Vereniging.Werkingsgebied.NietVanToepassing.Naam,
            },
        ];

        document.DatumLaatsteAanpassing = werkingsgebiedenWerdenNietVanToepassing
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, werkingsgebiedenWerdenNietVanToepassing);
    }

    public void Apply(IEvent<LidmaatschapWerdToegevoegd> lidmaatschapWerdToegevoegd, PowerBiExportDocument document)
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Append(
                new Lidmaatschap(
                    lidmaatschapWerdToegevoegd.Data.Lidmaatschap.LidmaatschapId,
                    lidmaatschapWerdToegevoegd.Data.Lidmaatschap.AndereVereniging,
                    lidmaatschapWerdToegevoegd.Data.Lidmaatschap.DatumVan.FormatAsBelgianDate(),
                    lidmaatschapWerdToegevoegd.Data.Lidmaatschap.DatumTot.FormatAsBelgianDate(),
                    lidmaatschapWerdToegevoegd.Data.Lidmaatschap.Identificatie,
                    lidmaatschapWerdToegevoegd.Data.Lidmaatschap.Beschrijving,
                    lidmaatschapWerdToegevoegd.Data.Lidmaatschap.Status
                )
            )
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();

        document.DatumLaatsteAanpassing = lidmaatschapWerdToegevoegd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, lidmaatschapWerdToegevoegd);
    }

    public void Apply(IEvent<LidmaatschapWerdGewijzigd> lidmaatschapWerdGewijzigd, PowerBiExportDocument document)
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.UpdateSingle(
                identityFunc: l => l.LidmaatschapId == lidmaatschapWerdGewijzigd.Data.Lidmaatschap.LidmaatschapId,
                update: l =>
                    l with
                    {
                        Van = lidmaatschapWerdGewijzigd.Data.Lidmaatschap.DatumVan.FormatAsBelgianDate(),
                        Tot = lidmaatschapWerdGewijzigd.Data.Lidmaatschap.DatumTot.FormatAsBelgianDate(),
                        Identificatie = lidmaatschapWerdGewijzigd.Data.Lidmaatschap.Identificatie,
                        Beschrijving = lidmaatschapWerdGewijzigd.Data.Lidmaatschap.Beschrijving,
                        Status = lidmaatschapWerdGewijzigd.Data.Lidmaatschap.Status,
                    }
            )
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();

        document.DatumLaatsteAanpassing = lidmaatschapWerdGewijzigd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, lidmaatschapWerdGewijzigd);
    }

    public void Apply(IEvent<LidmaatschapWerdGeactiveerd> @event, PowerBiExportDocument document) =>
        WijzigStatusVanLidmaatschap(@event, @event.Data.LidmaatschapId, LidmaatschapStatus.Actief, document);

    public void Apply(IEvent<LidmaatschapWerdVerlopen> @event, PowerBiExportDocument document) =>
        WijzigStatusVanLidmaatschap(@event, @event.Data.LidmaatschapId, LidmaatschapStatus.Verlopen, document);

    private void WijzigStatusVanLidmaatschap(
        IEvent @event,
        int lidmaatschapId,
        LidmaatschapStatus status,
        PowerBiExportDocument document
    )
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.UpdateSingle(
                identityFunc: l => l.LidmaatschapId == lidmaatschapId,
                update: l => l with { Status = status.Value }
            )
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<LidmaatschapWerdVerwijderd> lidmaatschapWerdVerwijderd, PowerBiExportDocument document)
    {
        document.Lidmaatschappen = document
            .Lidmaatschappen.Where(l => l.LidmaatschapId != lidmaatschapWerdVerwijderd.Data.Lidmaatschap.LidmaatschapId)
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();

        document.DatumLaatsteAanpassing = lidmaatschapWerdVerwijderd
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, lidmaatschapWerdVerwijderd);
    }

    public void Apply(
        IEvent<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> @event,
        PowerBiExportDocument document
    )
    {
        document.Verenigingstype = PowerBiExportMapper.MapVerenigingstype(
            DecentraalBeheer.Vereniging.Verenigingstype.VZER
        );

        document.Verenigingssubtype = VerenigingssubtypeCode.Default.Map<Verenigingssubtype>();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ContactgegevenKonNietOvergenomenWordenUitKBO> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<MaatschappelijkeZetelKonNietOvergenomenWordenUitKbo> @event,
        PowerBiExportDocument document
    )
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<AdresHeeftGeenVerschillenMetAdressenregister> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> @event, PowerBiExportDocument document)
    {
        document.Status = @event.Data.VorigeStatus;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingAanvaarddeCorrectieDubbeleVereniging> @event, PowerBiExportDocument document)
    {
        document.CorresponderendeVCodes = document
            .CorresponderendeVCodes.Where(x => x != @event.Data.VCodeDubbeleVereniging)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> @event, PowerBiExportDocument document)
    {
        document.Status = VerenigingStatus.Dubbel;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

#pragma warning disable CS0618
    /// <summary>
    ///     Neemt de overgenomen gegevens over op de authentieke vereniging.
    ///     Van vertegenwoordigers wordt enkel het aantal bijgehouden; bankrekeningnummers zonder persoonsgegevens.
    /// </summary>
    public void Apply(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        PowerBiExportDocument document
    )
    {
        var overgenomen = @event.Data.OvergenomenGegevens;
        var basisgegevens = overgenomen.Basisgegevens;
        var bron = @event.Data.Bron;

        if (basisgegevens.KorteNaam is not null)
            document.KorteNaam = basisgegevens.KorteNaam.NieuweWaarde;

        if (basisgegevens.KorteBeschrijving is not null)
            document.KorteBeschrijving = basisgegevens.KorteBeschrijving.NieuweWaarde;

        if (basisgegevens.Startdatum is not null)
            document.Startdatum = basisgegevens.Startdatum.NieuweWaarde.ToString(WellknownFormats.DateOnly);

        if (basisgegevens.Doelgroep is not null)
            document.Doelgroep = PowerBiExportMapper.MapDoelgroep(basisgegevens.Doelgroep.NieuweWaarde, document.VCode);

        document.HoofdactiviteitenVerenigingsloket = document
            .HoofdactiviteitenVerenigingsloket.AddOrReplace(
                overgenomen.Hoofdactiviteiten.Select(x =>
                    PowerBiExportMapper.MapHoofdactiviteitVerenigingsloket(x.NieuweWaarde)
                ),
                h => h.Code
            )
            .ToArray();

        document.Werkingsgebieden = document
            .Werkingsgebieden.AddOrReplace(
                overgenomen.Werkingsgebieden.Select(x => PowerBiExportMapper.MapWerkingsgebied(x.NieuweWaarde)),
                w => w.Code
            )
            .ToArray();

        document.Contactgegevens = document
            .Contactgegevens.AddOrReplace(
                overgenomen.Contactgegevens.Select(x =>
                    PowerBiExportMapper.MapContactgegeven(x.NieuweWaarde, bron, document.VCode)
                ),
                c => c.ContactgegevenId
            )
            .OrderBy(c => c.ContactgegevenId)
            .ToArray();

        document.Locaties = document
            .Locaties.AddOrReplace(
                overgenomen.Locaties.Select(x => PowerBiExportMapper.MapLocatie(x.NieuweWaarde, bron, document.VCode)),
                l => l.LocatieId
            )
            .OrderBy(l => l.LocatieId)
            .ToArray();

        // Een verrijkte vertegenwoordiger bestond al op de authentieke vereniging en telt dus niet opnieuw mee.
        document.AantalVertegenwoordigers += overgenomen.Vertegenwoordigers.Count(x =>
            x.Actie != SamenvoegingDubbeleVereniging.Acties.Verrijkt
        );

        document.Bankrekeningnummers = document
            .Bankrekeningnummers.AddOrReplace(
                overgenomen.Bankrekeningnummers.Select(x =>
                    PowerBiExportMapper.MapBankrekeningnummer(
                        x.NieuweWaarde.BankrekeningnummerId,
                        x.NieuweWaarde.Doel,
                        x.NieuweWaarde.BevestigdDoor.Select(b => new GegevensInitiator
                            {
                                OvoCode = b.OvoCode,
                                Naam = b.Naam,
                            })
                            .ToArray(),
                        bron
                    )
                ),
                b => b.BankrekeningnummerId
            )
            .OrderBy(b => b.BankrekeningnummerId)
            .ToArray();

        document.Erkenningen = document
            .Erkenningen.AddOrReplace(
                overgenomen.Erkenningen.Select(x => new Erkenning
                {
                    ErkenningId = x.NieuweWaarde.ErkenningId,
                    Startdatum = x.NieuweWaarde.Startdatum.FormatAsBelgianDate(),
                    Einddatum = x.NieuweWaarde.Einddatum.FormatAsBelgianDate(),
                    Hernieuwingsdatum = x.NieuweWaarde.Hernieuwingsdatum.FormatAsBelgianDate(),
                    HernieuwingsUrl = x.NieuweWaarde.HernieuwingsUrl,
                    Status = x.NieuweWaarde.Status,
                    GeregistreerdDoor = new GegevensInitiator
                    {
                        Naam = x.NieuweWaarde.GeregistreerdDoor.Naam,
                        OvoCode = x.NieuweWaarde.GeregistreerdDoor.OvoCode,
                    },
                    IpdcProduct = new IpdcProduct
                    {
                        Naam = x.NieuweWaarde.IpdcProduct.Naam,
                        Nummer = x.NieuweWaarde.IpdcProduct.Nummer,
                    },
                    RedenSchorsing = x.NieuweWaarde.RedenSchorsing,
                }),
                e => e.ErkenningId
            )
            .OrderBy(e => e.ErkenningId)
            .ToArray();

        document.Lidmaatschappen = document
            .Lidmaatschappen.AddOrReplace(
                overgenomen.Lidmaatschappen.Select(x => new Lidmaatschap(
                    x.NieuweWaarde.LidmaatschapId,
                    x.NieuweWaarde.AndereVereniging,
                    x.NieuweWaarde.DatumVan.FormatAsBelgianDate(),
                    x.NieuweWaarde.DatumTot.FormatAsBelgianDate(),
                    x.NieuweWaarde.Identificatie,
                    x.NieuweWaarde.Beschrijving,
                    x.NieuweWaarde.Status
                )),
                l => l.LidmaatschapId
            )
            .OrderBy(l => l.LidmaatschapId)
            .ToArray();

        if (overgenomen.SubverenigingVan is not null)
        {
            var subverenigingVan = overgenomen.SubverenigingVan.NieuweWaarde;

            document.Verenigingssubtype = VerenigingssubtypeCode.Subvereniging.Map<Verenigingssubtype>();
            document.SubverenigingVan = new SubverenigingVan
            {
                AndereVereniging = subverenigingVan.AndereVereniging,
                Identificatie = subverenigingVan.Identificatie,
                Beschrijving = subverenigingVan.Beschrijving,
            };
        }

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }
#pragma warning restore CS0618

    public void Apply(IEvent<VerenigingAanvaarddeDubbeleVereniging> @event, PowerBiExportDocument document)
    {
        document.CorresponderendeVCodes = document
            .CorresponderendeVCodes.Append(@event.Data.VCodeDubbeleVereniging)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> @event,
        PowerBiExportDocument document
    )
    {
        document.Status = @event.Data.VorigeStatus;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<SynchronisatieMetKboWasSuccesvol> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingWerdIngeschrevenOpWijzigingenUitKbo> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> @event,
        PowerBiExportDocument document
    )
    {
        document.Verenigingssubtype = VerenigingssubtypeCode.FeitelijkeVereniging.Map<Verenigingssubtype>();
        ;
        document.SubverenigingVan = null;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> @event, PowerBiExportDocument document)
    {
        document.Verenigingssubtype = VerenigingssubtypeCode.NietBepaald.Map<Verenigingssubtype>();
        ;
        document.SubverenigingVan = null;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event, PowerBiExportDocument document)
    {
        document.Verenigingssubtype = VerenigingssubtypeCode.Subvereniging.Map<Verenigingssubtype>();
        ;

        document.SubverenigingVan = new SubverenigingVan
        {
            AndereVereniging = @event.Data.SubverenigingVan.AndereVereniging,
            // AndereVerenigingNaam = @event.Data.SubverenigingVan.AndereVerenigingNaam,
            Identificatie = @event.Data.SubverenigingVan.Identificatie,
            Beschrijving = @event.Data.SubverenigingVan.Beschrijving,
        };

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<SubverenigingRelatieWerdGewijzigd> @event, PowerBiExportDocument document)
    {
        document.SubverenigingVan = document.SubverenigingVan! with { AndereVereniging = @event.Data.AndereVereniging };

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<SubverenigingDetailsWerdenGewijzigd> @event, PowerBiExportDocument document)
    {
        document.SubverenigingVan = document.SubverenigingVan! with
        {
            Identificatie = @event.Data.Identificatie,
            Beschrijving = @event.Data.Beschrijving,
        };

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<GeotagsWerdenBepaald> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<BankrekeningnummerWerdToegevoegd> @event, PowerBiExportDocument document)
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.Append(
                PowerBiExportMapper.MapBankrekeningnummer(
                    @event.Data.BankrekeningnummerId,
                    @event.Data.Doel,
                    [],
                    @event.Data.Bron
                )
            )
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<BankrekeningnummerWerdGewijzigd> @event, PowerBiExportDocument document)
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.UpdateSingle(
                identityFunc: b => b.BankrekeningnummerId == @event.Data.BankrekeningnummerId,
                update: b => b with { Doel = @event.Data.Doel, Bron = @event.Data.Bron }
            )
            .OrderBy(b => b.BankrekeningnummerId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<BankrekeningnummerWerdToegevoegdVanuitKBO> @event, PowerBiExportDocument document)
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.Append(
                PowerBiExportMapper.MapBankrekeningnummer(
                    @event.Data.BankrekeningnummerId,
                    string.Empty,
                    [],
                    @event.Data.Bron
                )
            )
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<BankrekeningnummerWerdVerwijderdUitKBO> @event, PowerBiExportDocument document)
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.Where(b => b.BankrekeningnummerId != @event.Data.BankrekeningnummerId)
            .OrderBy(b => b.BankrekeningnummerId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<BankrekeningnummerWerdVerwijderd> @event, PowerBiExportDocument document)
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.Where(b => b.BankrekeningnummerId != @event.Data.BankrekeningnummerId)
            .OrderBy(b => b.BankrekeningnummerId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<AanwezigheidBankrekeningnummerValidatieDocumentWerdBevestigd> @event,
        PowerBiExportDocument document
    )
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.UpdateSingle(
                identityFunc: b => b.BankrekeningnummerId == @event.Data.BankrekeningnummerId,
                update: b =>
                    b with
                    {
                        BevestigdDoor = b
                            .BevestigdDoor.Append(
                                new GegevensInitiator()
                                {
                                    OvoCode = @event.Data.BevestigdDoor.OvoCode,
                                    Naam = @event.Data.BevestigdDoor.Naam,
                                }
                            )
                            .ToArray(),
                    }
            )
            .OrderBy(b => b.BankrekeningnummerId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<AanwezigheidBankrekeningnummerValidatieDocumentWerdOngedaanGemaakt> @event,
        PowerBiExportDocument document
    )
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.UpdateSingle(
                identityFunc: b => b.BankrekeningnummerId == @event.Data.BankrekeningnummerId,
                update: b =>
                    b with
                    {
                        BevestigdDoor = b
                            .BevestigdDoor.Where(x => x.OvoCode != @event.Data.OngedaanGemaaktDoor)
                            .ToArray(),
                    }
            )
            .OrderBy(b => b.BankrekeningnummerId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<BankrekeningnummerWerdOvergenomenVanuitKBO> @event, PowerBiExportDocument document)
    {
        document.Bankrekeningnummers = document
            .Bankrekeningnummers.UpdateSingle(
                identityFunc: b => b.BankrekeningnummerId == @event.Data.BankrekeningnummerId,
                update: b => b with { Bron = @event.Data.Bron }
            )
            .OrderBy(b => b.BankrekeningnummerId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd> @event,
        PowerBiExportDocument document
    )
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningWerdGeregistreerd> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.Append(
                new Erkenning
                {
                    ErkenningId = @event.Data.ErkenningId,
                    Startdatum = @event.Data.Startdatum.FormatAsBelgianDate(),
                    Einddatum = @event.Data.Einddatum.FormatAsBelgianDate(),
                    HernieuwingsUrl = @event.Data.HernieuwingsUrl,
                    Status = @event.Data.Status,
                    Hernieuwingsdatum = @event.Data.Hernieuwingsdatum.FormatAsBelgianDate(),
                    GeregistreerdDoor = new GegevensInitiator
                    {
                        Naam = @event.Data.GeregistreerdDoor.Naam,
                        OvoCode = @event.Data.GeregistreerdDoor.OvoCode,
                    },
                    IpdcProduct = new IpdcProduct
                    {
                        Naam = @event.Data.IpdcProduct.Naam,
                        Nummer = @event.Data.IpdcProduct.Nummer,
                    },
                    RedenSchorsing = string.Empty,
                }
            )
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningWerdGeschorst> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.UpdateSingle(
                identityFunc: b => b.ErkenningId == @event.Data.ErkenningId,
                update: b =>
                    b with
                    {
                        Status = ErkenningStatus.Geschorst.Value,
                        RedenSchorsing = @event.Data.RedenSchorsing,
                    }
            )
            .OrderBy(b => b.ErkenningId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningWerdGeactiveerd> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.UpdateSingle(
                identityFunc: b => b.ErkenningId == @event.Data.ErkenningId,
                update: b => b with { Status = ErkenningStatus.Actief.Value }
            )
            .OrderBy(b => b.ErkenningId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningWerdVerlopen> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.UpdateSingle(
                identityFunc: b => b.ErkenningId == @event.Data.ErkenningId,
                update: b => b with { Status = ErkenningStatus.Verlopen.Value }
            )
            .OrderBy(b => b.ErkenningId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningWerdGewijzigd> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.UpdateSingle(
                identityFunc: b => b.ErkenningId == @event.Data.ErkenningId,
                update: b =>
                    b with
                    {
                        Startdatum = @event.Data.Startdatum?.ToString(WellknownFormats.DateOnly),
                        Einddatum = @event.Data.Einddatum?.ToString(WellknownFormats.DateOnly),
                        Hernieuwingsdatum = @event.Data.Hernieuwingsdatum?.ToString(WellknownFormats.DateOnly),
                        HernieuwingsUrl = @event.Data.HernieuwingsUrl,
                        Status = @event.Data.Status,
                    }
            )
            .OrderBy(b => b.ErkenningId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<SchorsingVanErkenningWerdOpgeheven> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.UpdateSingle(
                identityFunc: b => b.ErkenningId == @event.Data.ErkenningId,
                update: b => b with { Status = @event.Data.Status, RedenSchorsing = string.Empty }
            )
            .OrderBy(b => b.ErkenningId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningRedenVanSchorsingWerdGecorrigeerd> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.UpdateSingle(
                identityFunc: b => b.ErkenningId == @event.Data.ErkenningId,
                update: b => b with { RedenSchorsing = @event.Data.RedenSchorsing }
            )
            .OrderBy(b => b.ErkenningId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningWerdVerwijderd> @event, PowerBiExportDocument document)
    {
        document.Erkenningen = document
            .Erkenningen.Where(x => x.ErkenningId != @event.Data.ErkenningId)
            .OrderBy(b => b.ErkenningId)
            .ToArray();

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<ErkenningOpvolgersWerdenToegevoegdAlsBeheerder> @event, PowerBiExportDocument document)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingWerdErkend> @event, PowerBiExportDocument document)
    {
        document.IsErkend = true;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingWerdNietLangerErkend> @event, PowerBiExportDocument document)
    {
        document.IsErkend = false;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingWerdInStopzettingGeplaatst> @event, PowerBiExportDocument document)
    {
        document.InStopzetting = true;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingWerdUitStopzettingGehaald> @event, PowerBiExportDocument document)
    {
        document.InStopzetting = false;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt> @event,
        PowerBiExportDocument document
    )
    {
        document.InStopzetting = false;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(
        IEvent<VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel> @event,
        PowerBiExportDocument document
    )
    {
        document.InStopzetting = false;

        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }

    public void Apply(IEvent<VerenigingWerdGeidentificeerdAlsKoepel> @event, PowerBiExportDocument document) =>
        UpdateDatumLaatsteAanpassingEnHistoriek(document, @event);

    public void Apply(IEvent<VerenigingWerdGeidentificeerdAlsGeenKoepel> @event, PowerBiExportDocument document) =>
        UpdateDatumLaatsteAanpassingEnHistoriek(document, @event);

    public void Apply(IEvent<KoepelstatusWerdTerugGezetNaarNietBepaald> @event, PowerBiExportDocument document) =>
        UpdateDatumLaatsteAanpassingEnHistoriek(document, @event);

    public void Apply(IEvent<KoepelstatusWerdTerugGezetNaarOnbekend> @event, PowerBiExportDocument document) =>
        UpdateDatumLaatsteAanpassingEnHistoriek(document, @event);

    public void Apply(IEvent<KoepelPrivacyverklaringWerdGeaccepteerd> @event, PowerBiExportDocument document) =>
        UpdateDatumLaatsteAanpassingEnHistoriek(document, @event);

    public void Apply(IEvent<KoepelPrivacyverklaringWerdIngetrokken> @event, PowerBiExportDocument document) =>
        UpdateDatumLaatsteAanpassingEnHistoriek(document, @event);

    private static void UpdateDatumLaatsteAanpassingEnHistoriek(PowerBiExportDocument document, IEvent @event)
    {
        document.DatumLaatsteAanpassing = @event
            .GetHeaderInstant(MetadataHeaderNames.Tijdstip)
            .ConvertAndFormatToBelgianDate();

        UpdateHistoriek(document, @event);
    }
}
