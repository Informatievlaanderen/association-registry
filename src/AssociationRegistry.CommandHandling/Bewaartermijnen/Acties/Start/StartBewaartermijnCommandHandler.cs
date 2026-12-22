namespace AssociationRegistry.CommandHandling.Bewaartermijnen.Acties.Start;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen;
using AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen.Messages;
using Events;
using Framework;
using Integrations.Slack;
using Microsoft.Extensions.Logging;
using Notifications;

public class StartBewaartermijnCommandHandler
{
    public async Task Handle(
        StartBewaartermijnCommand command,
        IEventStore eventStore,
        INotifier notifier,
        ILogger<StartBewaartermijnCommandHandler> logger,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var bewaartermijnId = new BewaartermijnId(
                VCode.Create(command.StreamKey),
                PersoonsgegevensType.Create(command.PersoonsgegevensType),
                command.EntityId
            );

            await BewaartermijnStarter.Start(
                eventStore,
                notifier,
                bewaartermijnId,
                command.Vervaldag,
                command.Reden,
                cancellationToken
            );

            logger.LogInformation("Bewaartermijn started with id: {0}", bewaartermijnId);
        }
        catch (Exception e)
        {
            await notifier.Notify(new EventSubscriptionBewaartermijnFailed(e.Message));

            throw;
        }
    }
}
