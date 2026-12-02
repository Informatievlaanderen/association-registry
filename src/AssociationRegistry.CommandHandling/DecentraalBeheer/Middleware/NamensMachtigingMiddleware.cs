namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.Framework;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using MartenDb.Store;

/// <summary>
///     Runs before the handler of every command that <see cref="ITargetsVereniging" />. Without vr-namens it does
///     nothing: a beheerder or a process acts.
/// </summary>
public static class NamensMachtigingMiddleware
{
    // The message *has* to be first in the parameter list
    public static async Task BeforeAsync(
        ICommandEnvelope<ITargetsVereniging> envelope,
        IAggregateSession aggregateSession,
        IClock clock
    )
    {
        var namens = envelope.Metadata.Namens;

        if (namens is null)
            return;

        // The handler checks the version, and whether the vereniging is verwijderd or dubbel, itself.
        var metadata = envelope.Metadata with
        {
            ExpectedVersion = null,
        };

        var vereniging = await aggregateSession.Load<VerenigingOfAnyKind>(
            envelope.Command.VCode,
            metadata,
            allowVerwijderdeVereniging: true,
            allowDubbeleVereniging: true
        );

        var handelendeVereniging =
            namens == envelope.Command.VCode ? vereniging : await LoadNamens(aggregateSession, namens, metadata);

        NamensMachtiging.Create(handelendeVereniging, vereniging, clock.Today);
    }

    /// <summary>Loads the vereniging from vr-namens: an unknown, verwijderde or dubbele vereniging cannot act.</summary>
    internal static async Task<VerenigingOfAnyKind> LoadNamens(
        IAggregateSession aggregateSession,
        VCode namens,
        CommandMetadata metadata
    )
    {
        try
        {
            return await aggregateSession.Load<VerenigingOfAnyKind>(namens, metadata);
        }
        catch (Exception exception) when (exception is AggregateNotFoundException or DomainException)
        {
            // unknown, verwijderd or dubbel: not a vereniging that can act
            throw new NamensIsNietGemachtigdVoorVereniging();
        }
    }
}
