namespace AssociationRegistry.Scheduled.Host.Lidmaatschappen.Actualiseer;

using CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.ActualiseerLidmaatschapStatus;
using Framework;
using Microsoft.Extensions.Logging;
using Queries;
using Wolverine;

/// <summary>
///     Sends a command per lidmaatschap to the durable Postgres queue: once SendAsync returns, the command is saved in
///     Postgres and survives a restart. The handler checks every lidmaatschap again on the stream of its vereniging.
/// </summary>
public class ActualiseerLidmaatschappenProcessor : IActualiseerLidmaatschappenProcessor
{
    private readonly ITeActualiserenLidmaatschappenQuery _query;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<ActualiseerLidmaatschappenProcessor> _logger;

    public ActualiseerLidmaatschappenProcessor(
        ITeActualiserenLidmaatschappenQuery query,
        IMessageBus messageBus,
        ILogger<ActualiseerLidmaatschappenProcessor> logger
    )
    {
        _query = query;
        _messageBus = messageBus;
        _logger = logger;
    }

    public async Task ActualiseerLidmaatschappen(CancellationToken cancellationToken)
    {
        var lidmaatschappen = await _query.ExecuteAsync(cancellationToken);

        _logger.LogInformation(
            "Er werden {Aantal} lidmaatschappen gevonden waarvan de status wijzigt.",
            lidmaatschappen.Count
        );

        foreach (var lidmaatschap in lidmaatschappen)
        {
            var command = new CommandEnvelope<ActualiseerLidmaatschapStatusCommand>(
                new ActualiseerLidmaatschapStatusCommand(lidmaatschap.VCode, lidmaatschap.LidmaatschapId),
                CommandMetadata.ForDigitaalVlaanderenProcess
            );

            await _messageBus.SendAsync(command);
        }
    }
}

public interface IActualiseerLidmaatschappenProcessor
{
    Task ActualiseerLidmaatschappen(CancellationToken cancellationToken);
}
