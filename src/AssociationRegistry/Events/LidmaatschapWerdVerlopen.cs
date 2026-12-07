namespace AssociationRegistry.Events;

/// <summary>
///     The tot-datum of the lidmaatschap passed: the job of the scheduled host set it to Verlopen.
/// </summary>
public record LidmaatschapWerdVerlopen(string VCode, int LidmaatschapId) : IEvent;
