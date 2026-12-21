namespace AssociationRegistry.CommandHandling.Bewaartermijnen.Acties.Annuleren;

using AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen.Messages;
using Wolverine;

public class AnnuleerBewaartermijnenVoorVerenigingMessageHandler
{
    public async Task Handle(
        AnnuleerBewaartermijnenVoorVerenigingMessage message,
        IMessageBus messageBus,
        CancellationToken cancellationToken
    )
    {
        await messageBus.InvokeAsync(message.ToCommand(), cancellationToken);
    }
}
