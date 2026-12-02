namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Locaties.WijzigMaatschappelijkeZetel;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;

public record WijzigMaatschappelijkeZetelCommand(
    VCode VCode,
    WijzigMaatschappelijkeZetelCommand.Locatie TeWijzigenLocatie
) : ITargetsVereniging
{
    public record Locatie(int LocatieId, bool? IsPrimair, string? Naam);
}
