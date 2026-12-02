namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;

using AssociationRegistry.DecentraalBeheer.Vereniging;

/// <summary>
///     A command that changes one vereniging. With vr-namens, <see cref="NamensMachtigingMiddleware" /> checks that the
///     vereniging from vr-namens may act on it. Commands that lay the relation themselves (relatieaanvragen, verfijnen
///     naar subvereniging) keep their own rules and do not get this.
/// </summary>
public interface ITargetsVereniging
{
    VCode VCode { get; }
}
