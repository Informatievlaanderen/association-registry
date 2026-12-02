namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Bankrekeningen.WijzigBankrekening;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Bankrekeningen;

public record WijzigBankrekeningnummerCommand(VCode VCode, TeWijzigenBankrekeningnummer Bankrekeningnummer)
    : ITargetsVereniging
{
    protected virtual bool PrintMembers(System.Text.StringBuilder builder)
    {
        builder.Append($"VCode = {VCode}, ");
        return true;
    }
}
