namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.VerwijderVereniging;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;

public record VerwijderVerenigingCommand(VCode VCode, string Reden) : ITargetsVereniging;
