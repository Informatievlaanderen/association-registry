namespace AssociationRegistry.Admin.Schema.Historiek;

/// <param name="Namens">
///     The vCode from vr-namens: the vereniging on whose behalf the action was done. Empty when a beheerder or a process
///     acted, and for events from before vr-namens was stored.
/// </param>
public record BeheerVerenigingHistoriekGebeurtenis(
    string Beschrijving,
    string Gebeurtenis,
    object? Data = null,
    string Initiator = "",
    string Tijdstip = "",
    string Namens = ""
);
