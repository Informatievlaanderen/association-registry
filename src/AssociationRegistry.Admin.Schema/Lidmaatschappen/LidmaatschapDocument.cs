namespace AssociationRegistry.Admin.Schema.Lidmaatschappen;

using JasperFx;

/// <summary>
///     One lidmaatschap of a vereniging, for the job of the scheduled host that activates the lidmaatschap when its
///     van-datum comes, and lets it expire when its tot-datum has passed.
/// </summary>
public class LidmaatschapDocument
{
    [Identity]
    public string Id { get; set; } = null!;

    public string VCode { get; set; } = null!;
    public int LidmaatschapId { get; set; }
    public string Status { get; set; } = null!;

    /// <summary><c>null</c> when the lidmaatschap has no van-datum.</summary>
    public DateOnly? Van { get; set; }

    /// <summary><c>null</c> when the lidmaatschap has no tot-datum: it never expires.</summary>
    public DateOnly? Tot { get; set; }

    public static string CreateId(string vCode, int lidmaatschapId) => $"{vCode}-{lidmaatschapId}";
}
