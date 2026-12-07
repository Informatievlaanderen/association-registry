namespace AssociationRegistry.Test.E2E.Framework.Mappers;

using AssociationRegistry.Framework;
using DecentraalBeheer.Vereniging;

/// <summary>
///     The status the API returns for a lidmaatschap, decided by the domain rule on today's date: the E2E host runs on
///     the real clock, and the request dates are random.
/// </summary>
public static class LidmaatschapStatusMapper
{
    public static string MapStatus(DateOnly? van, DateOnly? tot) =>
        LidmaatschapStatus
            .Bepaal(new Geldigheidsperiode(new GeldigVan(van), new GeldigTot(tot)), new Clock().Today)
            .Value;
}
