namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;

/// <summary>
///     A command that registers a new vereniging. With vr-namens, <see cref="GeregistreerdNamensMiddleware" /> checks that
///     the vereniging from vr-namens exists; the events of the registration carry it as metadata, so the historiek shows
///     on whose behalf the vereniging was registered.
/// </summary>
public interface IRegistreertVereniging;
