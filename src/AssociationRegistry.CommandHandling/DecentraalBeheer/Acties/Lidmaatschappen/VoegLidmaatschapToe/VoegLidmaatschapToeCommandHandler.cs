namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.VoegLidmaatschapToe;

using System.Threading;
using System.Threading.Tasks;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using Framework;
using MartenDb.Store;

public class VoegLidmaatschapToeCommandHandler
{
    private readonly IAggregateSession _aggregateSession;
    private readonly IRelatieaanvraagRepository _relatieaanvraagRepository;
    private readonly IClock _clock;

    public VoegLidmaatschapToeCommandHandler(
        IAggregateSession aggregateSession,
        IRelatieaanvraagRepository relatieaanvraagRepository,
        IClock clock
    )
    {
        _aggregateSession = aggregateSession;
        _relatieaanvraagRepository = relatieaanvraagRepository;
        _clock = clock;
    }

    public async Task<EntityCommandResult> Handle(
        CommandEnvelope<VoegLidmaatschapToeCommand> envelope,
        CancellationToken cancellationToken = default
    )
    {
        var command = envelope.Command;

        var vereniging = await _aggregateSession.Load<VerenigingOfAnyKind>(command.VCode, metadata: envelope.Metadata);

        // The koepel is only read: it does not change, so the If-Match of the vereniging does not apply to it.
        var koepel = BeoogdeKoepel.Create(await LoadKoepel(command.Lidmaatschap.AndereVereniging, envelope.Metadata));

        var openRelatieaanvragen = await _relatieaanvraagRepository.GetOpenRelatieaanvragen(
            koepel.VCode,
            command.VCode,
            cancellationToken
        );

        var toegevoegdLidmaatschap = vereniging.VoegLidmaatschapToe(
            command.Lidmaatschap,
            koepel,
            openRelatieaanvragen,
            _clock.Today
        );

        var result = await _aggregateSession.Save(
            vereniging: vereniging,
            metadata: envelope.Metadata,
            cancellationToken: cancellationToken
        );

        return EntityCommandResult.Create(
            command.VCode,
            entityId: toegevoegdLidmaatschap.LidmaatschapId,
            streamActionResult: result
        );
    }

    private async Task<VerenigingOfAnyKind> LoadKoepel(VCode koepel, CommandMetadata metadata)
    {
        try
        {
            return await _aggregateSession.Load<VerenigingOfAnyKind>(koepel, metadata with { ExpectedVersion = null });
        }
        catch (VerenigingIsVerwijderd)
        {
            throw new VerenigingKanGeenLidWordenVanVerwijderdeVereniging();
        }
    }
}
