namespace AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen;

/// <summary>Why a bewaartermijn was geannuleerd: the reden of <c>BewaartermijnWerdGeannuleerd</c>.</summary>
public static class BewaartermijnAnnuleringsreden
{
    public const string VerenigingWerdGecorrigeerdNaarActief = "De vereniging werd in KBO gecorrigeerd naar actief.";

    public const string VertegenwoordigerVanActieveVereniging =
        "De vertegenwoordiger is bij het verlopen van de bewaartermijn vertegenwoordiger van een actieve vereniging.";
}
