namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.WijzigLidmaatschap;

using System.Threading;
using System.Threading.Tasks;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.Framework;
using MartenDb.Store;

public class WijzigLidmaatschapCommandHandler
{
    private readonly IAggregateSession _aggregateSession;
    private readonly IClock _clock;

    public WijzigLidmaatschapCommandHandler(IAggregateSession aggregateSession, IClock clock)
    {
        _aggregateSession = aggregateSession;
        _clock = clock;
    }

    public async Task<CommandResult> Handle(
        CommandEnvelope<WijzigLidmaatschapCommand> envelope,
        CancellationToken cancellationToken = default
    )
    {
        var vereniging = await _aggregateSession.Load<VerenigingOfAnyKind>(
            VCode.Create(envelope.Command.VCode),
            envelope.Metadata
        );

        vereniging.WijzigLidmaatschap(envelope.Command.Lidmaatschap, _clock.Today);

        var result = await _aggregateSession.Save(vereniging, envelope.Metadata, cancellationToken);

        return CommandResult.Create(VCode.Create(envelope.Command.VCode), result);
    }
}
