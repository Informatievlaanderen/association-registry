namespace AssociationRegistry.Admin.Schema.Koepelrelaties;

using System.Linq.Expressions;
using Constants;
using DecentraalBeheer.Relatieaanvragen;
using JasperFx;

/// <summary>
///     One relatie between a koepel and a vereniging: a lidmaatschap of the vereniging with the koepel, or the
///     vereniging being a subvereniging of the koepel. A koepel can have thousands of them, so each relatie is its own
///     document: a change of one vereniging only touches its own few relaties.
/// </summary>
public class KoepelrelatieDocument
{
    [Identity]
    public string Id { get; set; } = null!;

    public string KoepelVCode { get; set; } = null!;

    /// <summary>The lid or the subvereniging.</summary>
    public string VCode { get; set; } = null!;

    /// <summary>One of <see cref="RelatieType.Labels" />.</summary>
    public string Relatietype { get; set; } = null!;

    /// <summary>The naam of the lid or the subvereniging.</summary>
    public string Naam { get; set; } = null!;

    /// <summary>
    ///     The vereniging is an actief lid of the koepel (its lidmaatschap has status Actief, set by the domain and
    ///     later by the nightly job), or its subvereniging (always actief). What a koepel may do on behalf of the
    ///     vereniging depends on it. The status of the vereniging does not matter here.
    /// </summary>
    public bool Actief { get; set; }

    /// <summary>The verenigingsstatus of the lid or the subvereniging, one of <see cref="VerenigingStatus" />.</summary>
    public string Verenigingsstatus { get; set; } = null!;

    public static string LidmaatschapId(string vCode, int lidmaatschapId) => $"{vCode}-L{lidmaatschapId}";

    /// <summary>A vereniging is the subvereniging of at most one koepel.</summary>
    public static string SubverenigingId(string vCode) => $"{vCode}-SUB";

    /// <summary>The lists leden and subverenigingen only show an actieve vereniging, on top of <see cref="Actief" />.</summary>
    public static Expression<Func<KoepelrelatieDocument, bool>> VerenigingIsActief =>
        relatie => relatie.Verenigingsstatus == VerenigingStatus.Actief;
}
