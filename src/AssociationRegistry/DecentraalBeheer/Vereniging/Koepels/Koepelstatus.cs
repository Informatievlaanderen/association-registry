namespace AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;

/// <summary>
///     Whether a vereniging is a koepel. <see cref="NietBepaald" /> is where every vereniging starts: nobody decided
///     yet. It cannot be chosen: a koepelstatus that was decided is set back to <see cref="Onbekend" />. The rules treat
///     both the same: only <see cref="Koepel" /> and <see cref="GeenKoepel" /> allow or block something.
/// </summary>
public record Koepelstatus
{
    public static class Labels
    {
        public const string Koepel = "Koepel";
        public const string GeenKoepel = "GeenKoepel";
        public const string Onbekend = "Onbekend";
        public const string NietBepaald = "NietBepaald";
    }

    public static readonly Koepelstatus Koepel = new(Labels.Koepel);
    public static readonly Koepelstatus GeenKoepel = new(Labels.GeenKoepel);
    public static readonly Koepelstatus Onbekend = new(Labels.Onbekend);
    public static readonly Koepelstatus NietBepaald = new(Labels.NietBepaald);

    public static readonly Koepelstatus[] All = [Koepel, GeenKoepel, Onbekend, NietBepaald];

    private Koepelstatus(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public bool IsKoepel => this == Koepel;
    public bool IsGeenKoepel => this == GeenKoepel;
    public bool IsNietBepaald => this == NietBepaald;

    // Case-insensitive like Contactgegeventype; Parse returns the canonical instance ('koepel' -> Koepel).
    public static Koepelstatus Parse(string value) => All.Single(status => Matches(status, value));

    public static bool IsValid(string? value) => All.Any(status => Matches(status, value));

    private static bool Matches(Koepelstatus status, string? value) =>
        string.Equals(status.Value, value, StringComparison.InvariantCultureIgnoreCase);

    public override string ToString() => Value;
}
