namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Bankrekeningen.MaakValidatieBankrekeningOngedaan;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;

public record MaakValidatieBankrekeningnummerOngedaanCommand(VCode VCode, int BankrekeningnummerId)
    : ITargetsVereniging;
