namespace AssociationRegistry.MartenDb.Upcasters.Persoonsgegevens;

using Admin.Schema.Persoonsgegevens;
using AssociationRegistry.Events;
using AssociationRegistry.Persoonsgegevens;
using Marten;

public class VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdUpcaster
{
    private readonly Func<IQuerySession> _querySessionFunc;

    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdUpcaster(Func<IQuerySession> querySessionFunc)
    {
        _querySessionFunc = querySessionFunc;
    }

    public async Task<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> UpcastAsync(
        VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens,
        CancellationToken ct
    )
    {
        await using var session = _querySessionFunc();

        Registratiedata.Vertegenwoordiger[] vertegenwoordigers = await GetVertegenwoordigersPersoonsgegevens(
            verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens,
            ct,
            session
        );
        Registratiedata.Bankrekeningnummer[] bankrekeningnummers = await GetBankrekeningnummerPersoonsgegevens(
            verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens,
            ct,
            session
        );

        return new VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd(
            VCode: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.VCode,
            Naam: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.Naam,
            KorteNaam: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.KorteNaam,
            KorteBeschrijving: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.KorteBeschrijving,
            Startdatum: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.Startdatum,
            Doelgroep: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.Doelgroep,
            IsUitgeschrevenUitPubliekeDatastroom: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.IsUitgeschrevenUitPubliekeDatastroom,
            Contactgegevens: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.Contactgegevens,
            Locaties: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.Locaties,
            Vertegenwoordigers: vertegenwoordigers,
            HoofdactiviteitenVerenigingsloket: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.HoofdactiviteitenVerenigingsloket,
            Bankrekeningnummers: bankrekeningnummers,
            DuplicatieInfo: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.DuplicatieInfo,
            GeregistreerdNamens: verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.GeregistreerdNamens
        );
    }

    private async Task<Registratiedata.Bankrekeningnummer?[]> GetBankrekeningnummerPersoonsgegevens(
        VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens,
        CancellationToken ct,
        IQuerySession session
    )
    {
        if (
            verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens
                .Bankrekeningnummers
                ?.Length
            is null
                or 0
        )
            return [];

        var bankrekeningRefIds = verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens
            .Bankrekeningnummers.Select(x => x.RefId)
            .ToList();

        var bankrekeningDocs = await session
            .Query<BankrekeningnummerPersoonsgegevensDocument>()
            .Where(x => bankrekeningRefIds.Contains(x.RefId))
            .ToListAsync(ct);

        var bankrekeningByRefId = bankrekeningDocs.ToDictionary(x => x.RefId);

        var bankrekeningnummers = verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens
            .Bankrekeningnummers.Select(b =>
            {
                bankrekeningByRefId.TryGetValue(b.RefId, out var doc);

                return doc is null
                    ? null
                    : new Registratiedata.Bankrekeningnummer(
                        doc.BankrekeningnummerId,
                        doc.Iban,
                        b.Doel,
                        doc.Titularissen
                    );
            })
            .ToArray();

        return bankrekeningnummers;
    }

    private static async Task<Registratiedata.Vertegenwoordiger?[]> GetVertegenwoordigersPersoonsgegevens(
        VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens,
        CancellationToken ct,
        IQuerySession session
    )
    {
        if (
            verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens.Vertegenwoordigers?.Length
            is null
                or 0
        )
            return [];

        var refIdsFromFeitelijkeVereniging =
            verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens
                .Vertegenwoordigers.Select(x => x.RefId)
                .ToList();

        var vertegenwoordigerPersoonsgegevens = await session
            .Query<VertegenwoordigerPersoonsgegevensDocument>()
            .Where(x => refIdsFromFeitelijkeVereniging.Contains(x.RefId))
            .ToListAsync(ct);

        var persoonsgegevensByRefId = vertegenwoordigerPersoonsgegevens.ToDictionary(x => x.RefId);

        var vertegenwoordigers = verenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens
            .Vertegenwoordigers.Select(v =>
            {
                persoonsgegevensByRefId.TryGetValue(v.RefId, out var doc);

                var vertegenwoordiger = new Registratiedata.Vertegenwoordiger(
                    v.VertegenwoordigerId,
                    doc?.Insz ?? WellKnownAnonymousFields.Geanonimiseerd,
                    v.IsPrimair,
                    doc?.Roepnaam ?? WellKnownAnonymousFields.Geanonimiseerd,
                    doc?.Rol ?? WellKnownAnonymousFields.Geanonimiseerd,
                    doc?.Voornaam ?? WellKnownAnonymousFields.Geanonimiseerd,
                    doc?.Achternaam ?? WellKnownAnonymousFields.Geanonimiseerd,
                    doc?.Email ?? WellKnownAnonymousFields.Geanonimiseerd,
                    doc?.Telefoon ?? WellKnownAnonymousFields.Geanonimiseerd,
                    doc?.Mobiel ?? WellKnownAnonymousFields.Geanonimiseerd,
                    doc?.SocialMedia ?? WellKnownAnonymousFields.Geanonimiseerd
                );

                return vertegenwoordiger;
            })
            .ToArray();

        return vertegenwoordigers;
    }
}
