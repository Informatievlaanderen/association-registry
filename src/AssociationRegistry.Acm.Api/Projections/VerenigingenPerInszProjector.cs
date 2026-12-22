namespace AssociationRegistry.Acm.Api.Projections;

using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Mappers;
using Events;
using JasperFx.Events;
using Marten;
using Persoonsgegevens;
using Schema.VerenigingenPerInsz;
using Vereniging;
using Vereniging = Schema.VerenigingenPerInsz.Vereniging;
using Verenigingssubtype = Schema.VerenigingenPerInsz.Verenigingssubtype;
using VerenigingStatus = Schema.Constants.VerenigingStatus;
using Verenigingstype = Schema.VerenigingenPerInsz.Verenigingstype;

public static class VerenigingenPerInszProjector
{
    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd werdGeregistreerd,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();

        foreach (var vertegenwoordiger in werdGeregistreerd.Vertegenwoordigers)
        {
            var vereniging = new Vereniging
            {
                VertegenwoordigerId = vertegenwoordiger.VertegenwoordigerId,
                VCode = werdGeregistreerd.VCode,
                Naam = werdGeregistreerd.Naam,
                Status = VerenigingStatus.Actief,
                KboNummer = string.Empty,
                Verenigingstype = MapVerenigingstype(werdGeregistreerd),
                Verenigingssubtype = MapVerenigingssubtype(werdGeregistreerd),
                IsHoofdvertegenwoordigerVan = true,
            };

            var verenigingenPerInszDocument = await ops.GetVerenigingenPerInszDocumentOrNew(vertegenwoordiger.Insz);
            verenigingenPerInszDocument.Verenigingen.Add(vereniging);
            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    private static Verenigingstype MapVerenigingstype(
        IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd werdGeregistreerd
    )
    {
        return werdGeregistreerd switch
        {
            FeitelijkeVerenigingWerdGeregistreerd => new(
                DecentraalBeheer.Vereniging.Verenigingstype.FeitelijkeVereniging.Code,
                DecentraalBeheer.Vereniging.Verenigingstype.FeitelijkeVereniging.Naam
            ),

            VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd => new(
                DecentraalBeheer.Vereniging.Verenigingstype.VZER.Code,
                DecentraalBeheer.Vereniging.Verenigingstype.VZER.Naam
            ),

            _ => throw new ArgumentOutOfRangeException(nameof(werdGeregistreerd)),
        };
    }

    private static Verenigingssubtype? MapVerenigingssubtype(
        IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd werdGeregistreerd
    )
    {
        return werdGeregistreerd switch
        {
            FeitelijkeVerenigingWerdGeregistreerd => null,

            VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd =>
                VerenigingssubtypeCode.Default.Map<Verenigingssubtype>(),

            _ => throw new ArgumentOutOfRangeException(nameof(werdGeregistreerd)),
        };
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        NaamWerdGewijzigd naamWerdGewijzigd,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(naamWerdGewijzigd.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            verenigingenPerInszDocument
                .Verenigingen.Single(vereniging => vereniging.VCode == naamWerdGewijzigd.VCode)
                .Naam = naamWerdGewijzigd.Naam;

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<NaamWerdGewijzigdInKbo> naamWerdGewijzigdInKbo,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(naamWerdGewijzigdInKbo.StreamKey!);

        foreach (var verenigingenPerInszDocument in documents)
        {
            verenigingenPerInszDocument
                .Verenigingen.Single(vereniging => vereniging.VCode == naamWerdGewijzigdInKbo.StreamKey!)
                .Naam = naamWerdGewijzigdInKbo.Data.Naam;

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<VerenigingenPerInszDocument> Apply(
        IEvent<VertegenwoordigerWerdToegevoegd> vertegenwoordigerWerdToegevoegd,
        IDocumentOperations ops
    )
    {
        var vCode = vertegenwoordigerWerdToegevoegd.StreamKey!;
        var vereniging = await ops.GetVerenigingDocument(vCode);
        var document = await ops.GetVerenigingenPerInszDocumentOrNew(vertegenwoordigerWerdToegevoegd.Data.Insz);

        document.Verenigingen.Add(
            new Vereniging
            {
                VertegenwoordigerId = vertegenwoordigerWerdToegevoegd.Data.VertegenwoordigerId,
                VCode = vereniging.VCode,
                Naam = vereniging.Naam,
                Status = vereniging.Status,
                KboNummer = vereniging.KboNummer,
                Verenigingstype = vereniging.VerenigingsType,
                Verenigingssubtype = vereniging.Verenigingssubtype,
                IsHoofdvertegenwoordigerVan = true,
                CorresponderendeVCodes = vereniging.CorresponderendeVCodes,
            }
        );

        return document;
    }

    public static async Task<VerenigingenPerInszDocument> Apply(
        IEvent<VertegenwoordigerWerdVerwijderd> vertegenwoordigerWerdVerwijderd,
        IDocumentOperations ops
    )
    {
        var vCode = vertegenwoordigerWerdVerwijderd.StreamKey!;
        var document = await ops.GetVerenigingenPerInszDocumentOrNew(vertegenwoordigerWerdVerwijderd.Data.Insz);

        document.Verenigingen = document.Verenigingen.Where(v => v.VCode != vCode).ToList();

        return document;
    }

    public static async Task<VerenigingenPerInszDocument> Apply(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsNietGekend> vertegenwoordigerWerdVerwijderd,
        IDocumentOperations ops
    )
    {
        var vCode = vertegenwoordigerWerdVerwijderd.StreamKey!;
        var document = await ops.GetVerenigingenPerInszDocumentOrNew(vertegenwoordigerWerdVerwijderd.Data.Insz);

        document.Verenigingen = document.Verenigingen.Where(v => v.VCode != vCode).ToList();

        return document;
    }

    public static async Task<VerenigingenPerInszDocument> Apply(
        IEvent<KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden> vertegenwoordigerWerdVerwijderd,
        IDocumentOperations ops
    )
    {
        var vCode = vertegenwoordigerWerdVerwijderd.StreamKey!;
        var document = await ops.GetVerenigingenPerInszDocumentOrNew(vertegenwoordigerWerdVerwijderd.Data.Insz);

        document.Verenigingen = document.Verenigingen.Where(v => v.VCode != vCode).ToList();

        return document;
    }

    public static async Task<VerenigingenPerInszDocument> Apply(
        IEvent<VertegenwoordigerWerdOvergenomenUitKBO> vertegenwoordigerWerdOvergenomenUitKbo,
        IDocumentOperations ops
    )
    {
        var vCode = vertegenwoordigerWerdOvergenomenUitKbo.StreamKey!;
        var vereniging = await ops.GetVerenigingDocument(vCode);
        var document = await ops.GetVerenigingenPerInszDocumentOrNew(vertegenwoordigerWerdOvergenomenUitKbo.Data.Insz);

        document.Verenigingen.Add(
            new Vereniging
            {
                VCode = vereniging.VCode,
                VertegenwoordigerId = vertegenwoordigerWerdOvergenomenUitKbo.Data.VertegenwoordigerId,
                Naam = vereniging.Naam,
                Status = vereniging.Status,
                KboNummer = vereniging.KboNummer,
                Verenigingstype = vereniging.VerenigingsType,
                Verenigingssubtype = vereniging.Verenigingssubtype,
                IsHoofdvertegenwoordigerVan = true,
            }
        );

        return document;
    }

    public static async Task<VerenigingenPerInszDocument> Apply(
        IEvent<VertegenwoordigerWerdToegevoegdVanuitKBO> @event,
        IDocumentOperations ops
    )
    {
        var vCode = @event.StreamKey!;
        var vereniging = await ops.GetVerenigingDocument(vCode);
        var document = await ops.GetVerenigingenPerInszDocumentOrNew(@event.Data.Insz);

        document.Verenigingen.Add(
            new Vereniging
            {
                VCode = vereniging.VCode,
                VertegenwoordigerId = @event.Data.VertegenwoordigerId,
                Naam = vereniging.Naam,
                Status = vereniging.Status,
                KboNummer = vereniging.KboNummer,
                Verenigingstype = vereniging.VerenigingsType,
                Verenigingssubtype = vereniging.Verenigingssubtype,
                IsHoofdvertegenwoordigerVan = true,
            }
        );

        return document;
    }

    public static async Task<VerenigingenPerInszDocument> Apply(
        IEvent<VertegenwoordigerWerdVerwijderdUitKBO> @event,
        IDocumentOperations ops
    )
    {
        var vCode = @event.StreamKey!;
        var document = await ops.GetVerenigingenPerInszDocumentOrNew(@event.Data.Insz);

        document.Verenigingen = document.Verenigingen.Where(v => v.VCode != vCode).ToList();

        return document;
    }

    /// <summary>
    ///     The bewaartermijn expired (e.g. of a gestopte vereniging): the person no longer finds the vereniging. The
    ///     event has no insz, so the documents are found by vCode and the vertegenwoordiger by its id.
    /// </summary>
    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd> @event,
        IDocumentOperations ops
    )
    {
        var vCode = @event.StreamKey!;
        var vertegenwoordigerId = @event.Data.VertegenwoordigerId;
        var documents = await ops.GetVerenigingenPerInszDocuments(vCode);

        bool IsDezeVertegenwoordiger(Vereniging v) => v.VCode == vCode && v.VertegenwoordigerId == vertegenwoordigerId;

        var gewijzigd = documents.Where(d => d.Verenigingen.Any(IsDezeVertegenwoordiger)).ToList();

        foreach (var document in gewijzigd)
            document.Verenigingen = document.Verenigingen.Where(v => !IsDezeVertegenwoordiger(v)).ToList();

        return gewijzigd;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingWerdGestopt> verenigingWerdGestopt,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(verenigingWerdGestopt.StreamKey!);

        foreach (var verenigingenPerInszDocument in documents)
        {
            verenigingenPerInszDocument
                .Verenigingen.Single(vereniging => vereniging.VCode == verenigingWerdGestopt.StreamKey!)
                .Status = VerenigingStatus.Gestopt;

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingWerdVerwijderd> verenigingWerdVerwijderd,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(verenigingWerdVerwijderd.StreamKey!);

        foreach (var verenigingenPerInszDocument in documents)
        {
            verenigingenPerInszDocument.Verenigingen = verenigingenPerInszDocument
                .Verenigingen.Where(v => v.VCode != verenigingWerdVerwijderd.StreamKey)
                .ToList();

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<RechtsvormWerdGewijzigdInKBO> rechtsvormWerdGewijzigdInKbo,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(rechtsvormWerdGewijzigdInKbo.StreamKey!);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == rechtsvormWerdGewijzigdInKbo.StreamKey!
            );

            vereniging.Verenigingstype = MapVereniging(
                DecentraalBeheer.Vereniging.Verenigingstype.Parse(rechtsvormWerdGewijzigdInKbo.Data.Rechtsvorm)
            );

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingAanvaarddeDubbeleVereniging> verenigingAanvaarddeDubbeleVereniging,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(verenigingAanvaarddeDubbeleVereniging.Data.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == verenigingAanvaarddeDubbeleVereniging.StreamKey!
            );

            vereniging.CorresponderendeVCodes = vereniging
                .CorresponderendeVCodes.Append(verenigingAanvaarddeDubbeleVereniging.Data.VCodeDubbeleVereniging)
                .ToArray();

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingWerdGemarkeerdAlsDubbelVan> verenigingWerdGemarkeerdAlsDubbelVan,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(verenigingWerdGemarkeerdAlsDubbelVan.Data.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == verenigingWerdGemarkeerdAlsDubbelVan.StreamKey!
            );

            vereniging.IsDubbel = true;

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt> weigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(
            weigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt.Data.VCode
        );

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == weigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt.StreamKey!
            );

            vereniging.IsDubbel = false;

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingAanvaarddeCorrectieDubbeleVereniging> verenigingAanvaarddeCorrectieDubbeleVereniging,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(
            verenigingAanvaarddeCorrectieDubbeleVereniging.Data.VCode
        );

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == verenigingAanvaarddeCorrectieDubbeleVereniging.StreamKey!
            );

            vereniging.CorresponderendeVCodes = vereniging
                .CorresponderendeVCodes.Where(w =>
                    w != verenigingAanvaarddeCorrectieDubbeleVereniging.Data.VCodeDubbeleVereniging
                )
                .ToArray();

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<MarkeringDubbeleVerengingWerdGecorrigeerd> markeringDubbeleVerengingWerdGecorrigeerd,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(markeringDubbeleVerengingWerdGecorrigeerd.Data.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == markeringDubbeleVerengingWerdGecorrigeerd.StreamKey!
            );

            vereniging.IsDubbel = false;

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid> @event,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(@event.Data.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == @event.StreamKey!
            );

            vereniging.Verenigingstype = new(
                DecentraalBeheer.Vereniging.Verenigingstype.VZER.Code,
                DecentraalBeheer.Vereniging.Verenigingstype.VZER.Naam
            );

            vereniging.Verenigingssubtype = VerenigingssubtypeCode.Default.Map<Verenigingssubtype>();
            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging> @event,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(@event.Data.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == @event.StreamKey!
            );

            vereniging.Verenigingssubtype = VerenigingssubtypeCode.FeitelijkeVereniging.Map<Verenigingssubtype>();

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingssubtypeWerdTerugGezetNaarNietBepaald> @event,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(@event.Data.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == @event.StreamKey!
            );

            vereniging.Verenigingssubtype = VerenigingssubtypeCode.NietBepaald.Map<Verenigingssubtype>();

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<VerenigingssubtypeWerdVerfijndNaarSubvereniging> @event,
        IDocumentOperations ops
    )
    {
        var docs = new List<VerenigingenPerInszDocument>();
        var documents = await ops.GetVerenigingenPerInszDocuments(@event.Data.VCode);

        foreach (var verenigingenPerInszDocument in documents)
        {
            var vereniging = verenigingenPerInszDocument.Verenigingen.Single(vereniging =>
                vereniging.VCode == @event.StreamKey!
            );

            vereniging.Verenigingssubtype = VerenigingssubtypeCode.Subvereniging.Map<Verenigingssubtype>();

            docs.Add(verenigingenPerInszDocument);
        }

        return docs;
    }

#pragma warning disable CS0618
    /// <summary>
    ///     Elke overgenomen vertegenwoordiger wordt vertegenwoordiger van de authentieke vereniging.
    ///     Werd de vereniging een subvereniging, dan krijgen ook de bestaande vertegenwoordigers dat subtype.
    /// </summary>
    public static async Task<List<VerenigingenPerInszDocument>> Apply(
        IEvent<DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging> @event,
        VerenigingDocument vereniging,
        IDocumentOperations ops
    )
    {
        var vCode = @event.StreamKey!;
        var documentsPerInsz = (await ops.GetVerenigingenPerInszDocuments(vCode)).ToDictionary(x => x.Insz);

        foreach (var document in documentsPerInsz.Values)
        foreach (var bestaandeVereniging in document.Verenigingen.Where(x => x.VCode == vCode))
            bestaandeVereniging.Verenigingssubtype = vereniging.Verenigingssubtype;

        var vertegenwoordigers = @event
            .Data.OvergenomenGegevens.Vertegenwoordigers.Select(x => x.NieuweWaarde)
            .Where(x => x.Insz != WellKnownAnonymousFields.Geanonimiseerd);

        foreach (var vertegenwoordiger in vertegenwoordigers)
        {
            if (!documentsPerInsz.TryGetValue(vertegenwoordiger.Insz, out var document))
            {
                document = await ops.GetVerenigingenPerInszDocumentOrNew(vertegenwoordiger.Insz);
                documentsPerInsz[vertegenwoordiger.Insz] = document;
            }

            document.Verenigingen = document
                .Verenigingen.Where(x =>
                    !(x.VCode == vCode && x.VertegenwoordigerId == vertegenwoordiger.VertegenwoordigerId)
                )
                .Append(
                    new Vereniging
                    {
                        VertegenwoordigerId = vertegenwoordiger.VertegenwoordigerId,
                        VCode = vereniging.VCode,
                        Naam = vereniging.Naam,
                        Status = vereniging.Status,
                        KboNummer = vereniging.KboNummer,
                        Verenigingstype = vereniging.VerenigingsType,
                        Verenigingssubtype = vereniging.Verenigingssubtype,
                        IsHoofdvertegenwoordigerVan = true,
                        CorresponderendeVCodes = vereniging.CorresponderendeVCodes,
                    }
                )
                .ToList();
        }

        return documentsPerInsz.Values.ToList();
    }
#pragma warning restore CS0618

    private static Verenigingstype MapVereniging(DecentraalBeheer.Vereniging.Verenigingstype verenigingstype) =>
        new(verenigingstype.Code, verenigingstype.Naam);
}
