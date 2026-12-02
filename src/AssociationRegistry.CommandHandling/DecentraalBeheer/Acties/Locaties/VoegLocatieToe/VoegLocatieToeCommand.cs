namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Locaties.VoegLocatieToe;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using Middleware;

public record VoegLocatieToeCommand(VCode VCode, Locatie Locatie) : ITargetsVereniging;
