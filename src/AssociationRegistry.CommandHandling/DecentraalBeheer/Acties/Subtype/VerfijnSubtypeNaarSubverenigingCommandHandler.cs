namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;

using System.Threading;
using System.Threading.Tasks;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.Framework;
using MartenDb.Store;

public class VerfijnSubtypeNaarSubverenigingCommandHandler
{
    private readonly IAggregateSession _aggregateSession;
    private readonly IRelatieaanvraagRepository _relatieaanvraagRepository;
    private readonly IClock _clock;

    public VerfijnSubtypeNaarSubverenigingCommandHandler(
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
        CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand> envelope,
        CancellationToken cancellationToken = default
    )
    {
        var command = envelope.Command;

        var vereniging = await _aggregateSession.Load<Vereniging>(VCode.Create(command.VCode), envelope.Metadata);

        VerenigingMetRechtspersoonlijkheid? koepel = null;
        var openRelatieaanvragen = OpenRelatieaanvragen.Geen;

        if (command.SubverenigingVan.AndereVereniging is not null)
        {
            koepel = await LoadKoepel(command.SubverenigingVan.AndereVereniging, envelope.Metadata);
            command.SubverenigingVan.AndereVerenigingNaam = koepel.Naam;

            openRelatieaanvragen = await _relatieaanvraagRepository.GetOpenRelatieaanvragen(
                koepel.VCode,
                vereniging.VCode,
                cancellationToken
            );
        }

        vereniging.VerfijnNaarSubvereniging(
            command.SubverenigingVan,
            command.HandelendeKoepel,
            koepel,
            openRelatieaanvragen,
            _clock.Today
        );

        var result = await _aggregateSession.Save(vereniging, envelope.Metadata, cancellationToken);

        return CommandResult.Create(VCode.Create(command.VCode), result);
    }

    private async Task<VerenigingMetRechtspersoonlijkheid> LoadKoepel(VCode vCode, CommandMetadata metadata)
    {
        try
        {
            // The koepel is only read: it does not change, so the If-Match of the vereniging does not apply to it.
            return await _aggregateSession.Load<VerenigingMetRechtspersoonlijkheid>(
                vCode,
                metadata with
                {
                    ExpectedVersion = null,
                }
            );
        }
        catch (VerenigingIsVerwijderd)
        {
            throw new AndereVerenigingIsVerwijderd();
        }
        catch (ActieIsNietToegestaanVoorVerenigingstype)
        {
            throw new ActieIsNietToegestaanVoorAndereVerenigingVerenigingstype();
        }
    }
}
