namespace AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen;

/// <summary>
///     Gepland until the vervaldag; then Verlopen (the persoonsgegevens are deleted) or Geannuleerd (they stay). Only a
///     geannuleerde bewaartermijn starts again.
/// </summary>
public record BewaartermijnStatus
{
    public static readonly BewaartermijnStatus Gepland = new(Labels.Gepland);
    public static readonly BewaartermijnStatus Verlopen = new(Labels.Verlopen);
    public static readonly BewaartermijnStatus Geannuleerd = new(Labels.Geannuleerd);

    public static readonly BewaartermijnStatus[] All = [Gepland, Verlopen, Geannuleerd];

    private BewaartermijnStatus(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;

    public static class Labels
    {
        public const string Gepland = "Gepland";
        public const string Verlopen = "Verlopen";
        public const string Geannuleerd = "Geannuleerd";
    }
}
