namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.StopVereniging;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;

public record StopVerenigingCommand(VCode VCode, Datum Einddatum) : ITargetsVereniging;
