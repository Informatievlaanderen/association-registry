namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.WijzigLidmaatschap;

using System.Threading;
using System.Threading.Tasks;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.Framework;
using MartenDb.Store;

public class WijzigLidmaatschapCommandHandler
{
    private readonly IAggregateSession _aggregateSession;
    private readonly IRelatieaanvraagRepository _relatieaanvraagRepository;
    private readonly IClock _clock;

    public WijzigLidmaatschapCommandHandler(
        IAggregateSession aggregateSession,
        IRelatieaanvraagRepository relatieaanvraagRepository,
        IClock clock
    )
    {
        _aggregateSession = aggregateSession;
        _relatieaanvraagRepository = relatieaanvraagRepository;
        _clock = clock;
    }

    public async Task<CommandResult> Handle(
        CommandEnvelope<WijzigLidmaatschapCommand> envelope,
        CancellationToken cancellationToken = default
    )
    {
        var vCode = VCode.Create(envelope.Command.VCode);
        var vereniging = await _aggregateSession.Load<VerenigingOfAnyKind>(vCode, envelope.Metadata);

        // An unknown lidmaatschap has no koepel: the vereniging refuses it with its own message.
        var koepel = vereniging.AndereVerenigingVanLidmaatschap(envelope.Command.Lidmaatschap.LidmaatschapId);

        var openRelatieaanvragen = koepel is null
            ? OpenRelatieaanvragen.Geen
            : await _relatieaanvraagRepository.GetOpenRelatieaanvragen(koepel, vCode, cancellationToken);

        vereniging.WijzigLidmaatschap(envelope.Command.Lidmaatschap, openRelatieaanvragen, _clock.Today);

        var result = await _aggregateSession.Save(vereniging, envelope.Metadata, cancellationToken);

        return CommandResult.Create(vCode, result);
    }
}
