namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;

using AssociationRegistry.Framework;
using MartenDb.Store;

/// <summary>
///     Runs before every registration of a vereniging (<see cref="IRegistreertVereniging" />). With vr-namens, that
///     vereniging must exist and may not be verwijderd or dubbel: the events of the registration carry it, and a VZER
///     keeps it as the vereniging it was registered on behalf of. Whether it is a koepel is checked when it acts on that
///     later, because its koepelstatus can still change.
/// </summary>
public static class GeregistreerdNamensMiddleware
{
    // The message *has* to be first in the parameter list
    public static async Task BeforeAsync(
        ICommandEnvelope<IRegistreertVereniging> envelope,
        IAggregateSession aggregateSession
    )
    {
        var namens = envelope.Metadata.Namens;

        if (namens is null)
            return;

        await NamensMachtigingMiddleware.LoadNamens(
            aggregateSession,
            namens,
            envelope.Metadata with
            {
                ExpectedVersion = null,
            }
        );
    }
}
