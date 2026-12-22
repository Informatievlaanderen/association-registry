namespace AssociationRegistry.Events;

/// <summary>
///     The bewaartermijn stops without deleting anything: the vertegenwoordiger is again a vertegenwoordiger of an active
///     vereniging. A new reason starts it again, with a new vervaldag. On the stream of the bewaartermijn.
/// </summary>
public record BewaartermijnWerdGeannuleerd(
    string BewaartermijnId,
    string VCode,
    string PersoonsgegevensType,
    int EntityId,
    string Reden
) : IEvent;
