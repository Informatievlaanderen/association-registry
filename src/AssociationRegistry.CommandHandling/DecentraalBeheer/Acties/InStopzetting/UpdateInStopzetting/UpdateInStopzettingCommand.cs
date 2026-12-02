namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.InStopzetting.UpdateInStopzetting;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using Middleware;

public record UpdateInStopzettingCommand(VCode VCode, bool InStopzetting) : ITargetsVereniging
{
    protected virtual bool PrintMembers(System.Text.StringBuilder builder)
    {
        builder.Append($"VCode = {VCode}, ");
        builder.Append($"InStopzetting = {InStopzetting}, ");

        return true;
    }
}
