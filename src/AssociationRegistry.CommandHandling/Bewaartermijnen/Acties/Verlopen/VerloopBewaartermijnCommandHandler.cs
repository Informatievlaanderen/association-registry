namespace AssociationRegistry.CommandHandling.Bewaartermijnen.Acties.Verlopen;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using Events;
using Framework;
using JasperFx.Events;
using Marten;
using NodaTime;
using NodaTime.Text;
using Persoonsgegevens;
using IEvent = Events.IEvent;

/// <summary>
///     Deleting persoonsgegevens cannot be undone, so it decides on the streams, when it runs: not on the
///     projection that found the bewaartermijn, nor on the reden that started it.
/// </summary>
public class VerloopBewaartermijnCommandHandler
{
    private readonly IVertegenwoordigerPersoonsgegevensRepository _persoonsgegevensRepository;
    private readonly IDocumentSession _session;

    public VerloopBewaartermijnCommandHandler(
        IVertegenwoordigerPersoonsgegevensRepository persoonsgegevensRepository,
        IDocumentSession session
    )
    {
        _persoonsgegevensRepository = persoonsgegevensRepository;
        _session = session;
    }

    public async Task Handle(CommandEnvelope<VerloopBewaartermijnCommand> enveloppe)
    {
        var command = enveloppe.Command;

        var bewaartermijnId = BewaartermijnId.CreateId(
            VCode.Create(command.VCode),
            PersoonsgegevensType.Vertegenwoordigers,
            command.VertegenwoordigerId
        );

        var bewaartermijn = await _session.Events.AggregateStreamAsync<BewaartermijnState>(bewaartermijnId);

        // The projection can lag behind: meanwhile verlopen, geannuleerd, or started again with a later vervaldag.
        if (bewaartermijn is null || !bewaartermijn.IsVerstrekenOp(SystemClock.Instance.GetCurrentInstant()))
            return;

        var vereniging =
            await _session.Events.AggregateStreamAsync<VerenigingState>(command.VCode)
            ?? throw new AggregateNotFoundException(command.VCode, typeof(VerenigingState));

        SetMetadata();

        if (vereniging.MayDeletePersoonsgegevensOf(command.VertegenwoordigerId))
            Verloop(bewaartermijn, command, vereniging);
        else
            AppendEvents(
                bewaartermijn.Id,
                [bewaartermijn.Annuleer(BewaartermijnAnnuleringsreden.VertegenwoordigerVanActieveVereniging)],
                bewaartermijn.Version
            );

        // With the expected versions: when either stream changed meanwhile, nothing is saved and the next run decides again.
        await _session.SaveChangesAsync();
    }

    private void Verloop(
        BewaartermijnState bewaartermijn,
        VerloopBewaartermijnCommand command,
        VerenigingState vereniging
    )
    {
        _persoonsgegevensRepository.Delete(command.VCode, command.VertegenwoordigerId);

        AppendEvents(bewaartermijn.Id, [bewaartermijn.Verloop()], bewaartermijn.Version);

        AppendEvents(
            command.VCode,
            [
                new VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd(
                    command.VCode,
                    command.VertegenwoordigerId,
                    bewaartermijn.Reden,
                    bewaartermijn.Vervaldag
                ),
            ],
            vereniging.Version
        );
    }

    private void SetMetadata()
    {
        var metadata = CommandMetadata.ForDigitaalVlaanderenProcess;

        _session.SetHeader(MetadataHeaderNames.Initiator, metadata.Initiator);
        _session.SetHeader(MetadataHeaderNames.Tijdstip, InstantPattern.General.Format(metadata.Tijdstip));
        _session.CorrelationId = metadata.CorrelationId.ToString();

        if (metadata.AdditionalMetadata is null)
            return;

        foreach (var item in metadata.AdditionalMetadata.Items)
            item.ApplyTo(_session);
    }

    private StreamAction AppendEvents(string aggregateId, IReadOnlyCollection<IEvent> events, long expectedVersion) =>
        _session.Events.Append(aggregateId, expectedVersion + events.Count, events);
}
