namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.ActualiseerLidmaatschapStatus;

using System.Threading;
using System.Threading.Tasks;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using EventStore;
using Framework;
using JasperFx.Core;
using MartenDb.Store;
using Wolverine.ErrorHandling;
using Wolverine.Runtime.Handlers;

/// <summary>
///     Runs in the scheduled host, from a durable Postgres queue, so a command can come more than once. The vereniging
///     decides on its own stream: a lidmaatschap that is gone, or whose status is already right, changes nothing.
/// </summary>
public class ActualiseerLidmaatschapStatusCommandHandler
{
    private readonly IAggregateSession _aggregateSession;
    private readonly IClock _clock;

    public ActualiseerLidmaatschapStatusCommandHandler(IAggregateSession aggregateSession, IClock clock)
    {
        _aggregateSession = aggregateSession;
        _clock = clock;
    }

    /// <summary>
    ///     A version conflict: something else saved on the vereniging between loading and saving. The retry loads it
    ///     again. After the retries the message goes to the error queue.
    /// </summary>
    public static void Configure(HandlerChain chain) =>
        chain
            .OnException<UnexpectedAggregateVersionException>()
            .RetryWithCooldown(1.Seconds(), 5.Seconds(), 15.Seconds())
            .Then.MoveToErrorQueue();

    public async Task<CommandResult> Handle(
        CommandEnvelope<ActualiseerLidmaatschapStatusCommand> envelope,
        CancellationToken cancellationToken = default
    )
    {
        var vCode = VCode.Create(envelope.Command.VCode);

        var vereniging = await _aggregateSession.Load<VerenigingOfAnyKind>(
            vCode,
            envelope.Metadata,
            allowDubbeleVereniging: true
        );

        vereniging.ActualiseerLidmaatschapStatus(new LidmaatschapId(envelope.Command.LidmaatschapId), _clock.Today);

        var result = await _aggregateSession.Save(vereniging, envelope.Metadata, cancellationToken);

        return CommandResult.Create(vCode, result);
    }
}
