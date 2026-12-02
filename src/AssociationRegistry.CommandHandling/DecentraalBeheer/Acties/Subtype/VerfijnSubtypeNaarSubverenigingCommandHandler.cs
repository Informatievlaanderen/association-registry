namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;

using System.Threading;
using System.Threading.Tasks;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.Framework;
using MartenDb.Store;

public class VerfijnSubtypeNaarSubverenigingCommandHandler
{
    private readonly IAggregateSession _aggregateSession;

    public VerfijnSubtypeNaarSubverenigingCommandHandler(IAggregateSession aggregateSession)
    {
        _aggregateSession = aggregateSession;
    }

    public async Task<CommandResult> Handle(
        CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand> envelope,
        CancellationToken cancellationToken = default
    )
    {
        var command = envelope.Command;

        var vereniging = await _aggregateSession.Load<Vereniging>(VCode.Create(command.VCode), envelope.Metadata);

        VerenigingMetRechtspersoonlijkheid? koepel = null;

        if (command.SubverenigingVan.AndereVereniging is not null)
        {
            koepel = await LoadKoepel(command.SubverenigingVan.AndereVereniging, envelope.Metadata);
            command.SubverenigingVan.AndereVerenigingNaam = koepel.Naam;
        }

        vereniging.VerfijnNaarSubvereniging(command.SubverenigingVan, command.HandelendeKoepel, koepel);

        var result = await _aggregateSession.Save(vereniging, envelope.Metadata, cancellationToken);

        return CommandResult.Create(VCode.Create(command.VCode), result);
    }

    private async Task<VerenigingMetRechtspersoonlijkheid> LoadKoepel(VCode vCode, CommandMetadata metadata)
    {
        try
        {
            return await _aggregateSession.Load<VerenigingMetRechtspersoonlijkheid>(vCode, metadata);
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
