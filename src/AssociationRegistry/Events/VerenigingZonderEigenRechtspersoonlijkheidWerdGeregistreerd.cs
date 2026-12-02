namespace AssociationRegistry.Events;

using System.Runtime.Serialization;
using Vereniging.Bronnen;

/// <param name="GeregistreerdNamens">
///     The vereniging from vr-namens on whose behalf this vereniging was registered; null without vr-namens and for
///     events from before vr-namens was stored.
/// </param>
public record VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens(
    string VCode,
    string Naam,
    string KorteNaam,
    string KorteBeschrijving,
    DateOnly? Startdatum,
    Registratiedata.Doelgroep Doelgroep,
    bool IsUitgeschrevenUitPubliekeDatastroom,
    Registratiedata.Contactgegeven[] Contactgegevens,
    Registratiedata.Locatie[] Locaties,
    Registratiedata.VertegenwoordigerZonderPersoonsgegevens[] Vertegenwoordigers,
    Registratiedata.HoofdactiviteitVerenigingsloket[] HoofdactiviteitenVerenigingsloket,
    Registratiedata.BankrekeningnummerZonderPersoonsgegevens[]? Bankrekeningnummers,
    Registratiedata.DuplicatieInfo? DuplicatieInfo,
    string? GeregistreerdNamens = null
) : IEvent, IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens
{
    [IgnoreDataMember]
    public Bron Bron => Bron.Initiator;
}

[Obsolete("These are the upcasted events, only use this in projections and State")]
public record VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd(
    string VCode,
    string Naam,
    string KorteNaam,
    string KorteBeschrijving,
    DateOnly? Startdatum,
    Registratiedata.Doelgroep Doelgroep,
    bool IsUitgeschrevenUitPubliekeDatastroom,
    Registratiedata.Contactgegeven[] Contactgegevens,
    Registratiedata.Locatie[] Locaties,
    Registratiedata.Vertegenwoordiger[] Vertegenwoordigers,
    Registratiedata.HoofdactiviteitVerenigingsloket[] HoofdactiviteitenVerenigingsloket,
    Registratiedata.Bankrekeningnummer[] Bankrekeningnummers,
    Registratiedata.DuplicatieInfo? DuplicatieInfo,
    string? GeregistreerdNamens = null
) : IEvent, IVerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd
{
    [IgnoreDataMember]
    public Bron Bron => Bron.Initiator;

    protected virtual bool PrintMembers(System.Text.StringBuilder builder)
    {
        builder.Append($"VCode = {VCode}, ");
        builder.Append($"Naam = {Naam}, ");
        builder.Append($"KorteNaam = {KorteNaam}, ");
        builder.Append($"KorteBeschrijving = {KorteBeschrijving}, ");
        builder.Append($"Startdatum = {Startdatum}, ");
        builder.Append($"Doelgroep = {Doelgroep}, ");
        builder.Append($"IsUitgeschrevenUitPubliekeDatastroom = {IsUitgeschrevenUitPubliekeDatastroom}, ");
        builder.Append($"Contactgegevens = {Contactgegevens.Length} items, ");
        builder.Append($"Locaties = {Locaties.Length} items, ");
        builder.Append($"Vertegenwoordigers = {Vertegenwoordigers.Length} items, ");
        builder.Append($"HoofdactiviteitenVerenigingsloket = {HoofdactiviteitenVerenigingsloket.Length} items, ");
        builder.Append($"Bankrekeningnummers = {Bankrekeningnummers.Length} items, ");
        builder.Append($"DuplicatieInfo = {DuplicatieInfo}, ");
        builder.Append($"GeregistreerdNamens = {GeregistreerdNamens}");
        return true;
    }
}
