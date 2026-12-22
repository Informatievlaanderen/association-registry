namespace AssociationRegistry.CommandHandling.Bewaartermijnen.Acties.Verlopen;

/// <summary>
///     Lets the bewaartermijn of a vertegenwoordiger verlopen, or annuleert it. The reden and vervaldag come from its
///     stream, not from the projection that found it.
/// </summary>
public record VerloopBewaartermijnCommand(string VCode, int VertegenwoordigerId);
