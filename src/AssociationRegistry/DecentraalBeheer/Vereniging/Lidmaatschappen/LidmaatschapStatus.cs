namespace AssociationRegistry.DecentraalBeheer.Vereniging;

/// <summary>
///     Where a lidmaatschap stands today, from its geldigheidsperiode: Gepland before the van-datum, Actief from van to
///     tot (both included), Verlopen after the tot-datum. Toevoegen and wijzigen set it at once; the job of the scheduled
///     host moves it on when a datum passes.
/// </summary>
public sealed record LidmaatschapStatus
{
    public static readonly LidmaatschapStatus Gepland = new(Labels.Gepland);
    public static readonly LidmaatschapStatus Actief = new(Labels.Actief);
    public static readonly LidmaatschapStatus Verlopen = new(Labels.Verlopen);

    public static readonly LidmaatschapStatus[] All = [Gepland, Actief, Verlopen];

    private LidmaatschapStatus(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static LidmaatschapStatus Bepaal(Geldigheidsperiode geldigheidsperiode, DateOnly today)
    {
        if (geldigheidsperiode.Van.IsInFutureOf(today))
            return Gepland;

        if (geldigheidsperiode.Tot.IsInPastOf(today))
            return Verlopen;

        return Actief;
    }

    /// <summary>From event data: the status the domain wrote, not checked again.</summary>
    public static LidmaatschapStatus Hydrate(string value) =>
        All.SingleOrDefault(status => status.Value == value) ?? new(value);

    public override string ToString() => Value;

    public static class Labels
    {
        public const string Gepland = "Gepland";
        public const string Actief = "Actief";
        public const string Verlopen = "Verlopen";
    }
}
