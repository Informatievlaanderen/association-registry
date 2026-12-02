namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;

using Acties.Registratie.RegistreerVerenigingZonderEigenRechtspersoonlijkheid;
using AssociationRegistry.Framework;
using MartenDb.Store;

/// <summary>
///     Runs before the registration of a vereniging. With vr-namens, that vereniging must exist and may not be verwijderd
///     or dubbel: the registration keeps it as the vereniging it was registered on behalf of. Whether it is a koepel is
///     checked when it acts on that later, because its koepelstatus can still change.
/// </summary>
public static class GeregistreerdNamensMiddleware
{
    // The message *has* to be first in the parameter list
    public static async Task BeforeAsync(
        CommandEnvelope<RegistreerVerenigingZonderEigenRechtspersoonlijkheidCommand> envelope,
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
