namespace AssociationRegistry.CommandHandling.Bewaartermijnen.Acties.Annuleren;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen;
using AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen.Messages;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using Framework;
using Microsoft.Extensions.Logging;

/// <summary>
///     After a correction naar actief in KBO, the bewaartermijnen of its stopzetting may not keep running. It
///     decides per vertegenwoordiger on the vereniging as it is now, not on the reden of the bewaartermijn: one who
///     died or was removed meanwhile keeps his bewaartermijn, and when the vereniging is gestopt again by now, nothing
///     is geannuleerd. A geannuleerde bewaartermijn starts again at the next stopzetting.
/// </summary>
public class AnnuleerBewaartermijnenVoorVerenigingCommandHandler
{
    public async Task Handle(
        AnnuleerBewaartermijnenVoorVerenigingCommand command,
        IEventStore eventStore,
        ILogger<AnnuleerBewaartermijnenVoorVerenigingCommandHandler> logger,
        CancellationToken cancellationToken
    )
    {
        var vereniging = await eventStore.Load<VerenigingState>(command.VCode, expectedVersion: null);
        var vCode = VCode.Create(command.VCode);

        var teBehouden = vereniging.Vertegenwoordigers.Where(vertegenwoordiger =>
            !vereniging.MayDeletePersoonsgegevensOf(vertegenwoordiger.VertegenwoordigerId)
        );

        foreach (var vertegenwoordiger in teBehouden)
        {
            var bewaartermijnId = BewaartermijnId.CreateId(
                vCode,
                PersoonsgegevensType.Vertegenwoordigers,
                vertegenwoordiger.VertegenwoordigerId
            );

            var bewaartermijn = await LoadIfExists(eventStore, bewaartermijnId);

            if (bewaartermijn is not { IsGepland: true })
                continue;

            await eventStore.Save(
                bewaartermijnId,
                bewaartermijn.Version,
                CommandMetadata.ForDigitaalVlaanderenProcess,
                cancellationToken,
                bewaartermijn.Annuleer(BewaartermijnAnnuleringsreden.VerenigingWerdGecorrigeerdNaarActief)
            );

            logger.LogInformation("Bewaartermijn geannuleerd met id: {BewaartermijnId}", bewaartermijnId);
        }
    }

    /// <summary>Not every vertegenwoordiger has a bewaartermijn, e.g. one added after the stopzetting was corrected.</summary>
    private static async Task<BewaartermijnState?> LoadIfExists(IEventStore eventStore, string bewaartermijnId)
    {
        try
        {
            return await eventStore.Load<BewaartermijnState>(bewaartermijnId, expectedVersion: null);
        }
        catch (AggregateNotFoundException)
        {
            return null;
        }
    }
}
