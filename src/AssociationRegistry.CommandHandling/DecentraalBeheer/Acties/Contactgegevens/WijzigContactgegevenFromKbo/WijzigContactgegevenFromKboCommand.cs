namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Contactgegevens.WijzigContactgegevenFromKbo;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;

public record WijzigContactgegevenFromKboCommand(
    VCode VCode,
    WijzigContactgegevenFromKboCommand.CommandContactgegeven Contactgegeven
) : ITargetsVereniging
{
    public record CommandContactgegeven(int ContacgegevenId, string? Beschrijving, bool? IsPrimair);
}
