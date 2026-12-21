namespace AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen.Messages;

/// <summary>From the projection host when a vereniging was gecorrigeerd naar actief in KBO.</summary>
public record AnnuleerBewaartermijnenVoorVerenigingMessage(string VCode)
{
    public AnnuleerBewaartermijnenVoorVerenigingCommand ToCommand() => new(VCode);
}

/// <summary>
///     Annuleert the geplande bewaartermijnen of the vertegenwoordigers whose persoonsgegevens may not be deleted.
/// </summary>
public record AnnuleerBewaartermijnenVoorVerenigingCommand(string VCode);
