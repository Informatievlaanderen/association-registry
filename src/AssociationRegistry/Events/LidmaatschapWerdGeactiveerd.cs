namespace AssociationRegistry.Events;

/// <summary>
///     The van-datum of the lidmaatschap was reached: the job of the scheduled host set it to Actief.
/// </summary>
public record LidmaatschapWerdGeactiveerd(string VCode, int LidmaatschapId) : IEvent;
