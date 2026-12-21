namespace AssociationRegistry.CommandHandling.Bewaartermijnen.Acties.Start;

using AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen;
using Events;
using Framework;
using Integrations.Slack;
using NodaTime;
using Notifications;

public static class BewaartermijnStarter
{
    /// <summary>
    ///     Starts the bewaartermijn. One that already exists is started again only when it was geannuleerd, with the new
    ///     vervaldag and reden. A geplande keeps its first vervaldag and after a verlopen one the persoonsgegevens
    ///     are gone: that collision is only notified.
    /// </summary>
    public static async Task Start(
        IEventStore eventStore,
        INotifier notifier,
        BewaartermijnId bewaartermijnId,
        Instant vervaldag,
        string reden,
        CancellationToken cancellationToken
    )
    {
        var metadata = CommandMetadata.ForDigitaalVlaanderenProcess;

        try
        {
            await eventStore.SaveNew(
                bewaartermijnId,
                metadata,
                cancellationToken,
                [
                    new BewaartermijnWerdGestartV2(
                        bewaartermijnId,
                        bewaartermijnId.VCode!,
                        bewaartermijnId.PersoonsgegevensType.Value,
                        bewaartermijnId.EntityId,
                        vervaldag,
                        reden
                    ),
                ]
            );
        }
        catch (Marten.Exceptions.ExistingStreamIdCollisionException e)
        {
            var bestaande = await eventStore.Load<BewaartermijnState>(bewaartermijnId, expectedVersion: null);

            if (!bestaande.KanHerstarten)
            {
                await notifier.Notify(new EventSubscriptionBewaartermijnFailed(e.Message));

                return;
            }

            await eventStore.Save(
                bewaartermijnId,
                bestaande.Version,
                metadata,
                cancellationToken,
                bestaande.Herstart(vervaldag, reden)
            );
        }
    }
}
