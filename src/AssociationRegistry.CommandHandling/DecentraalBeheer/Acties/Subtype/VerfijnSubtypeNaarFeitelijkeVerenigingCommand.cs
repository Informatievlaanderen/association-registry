namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;

public record VerfijnSubtypeNaarFeitelijkeVerenigingCommand(VCode VCode) : IWijzigSubtypeCommand, ITargetsVereniging { }
