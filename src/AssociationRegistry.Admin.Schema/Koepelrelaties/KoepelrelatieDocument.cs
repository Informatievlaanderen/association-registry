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
    ///     The lidmaatschap has status Actief (set by the domain and later by the nightly job), or it is a
    ///     subvereniging (always <c>true</c>). Only with the datums, see <see cref="IsActiefOp" />.
    /// </summary>
    public bool Actief { get; set; }

    /// <summary>The geldigheidsperiode of a lidmaatschap; <c>null</c> = no limit. A subvereniging has none.</summary>
    public DateOnly? Van { get; set; }

    public DateOnly? Tot { get; set; }

    /// <summary>The verenigingsstatus of the lid or the subvereniging, one of <see cref="VerenigingStatus" />.</summary>
    public string Verenigingsstatus { get; set; } = null!;

    public static string LidmaatschapId(string vCode, int lidmaatschapId) => $"{vCode}-L{lidmaatschapId}";

    /// <summary>A vereniging is the subvereniging of at most one koepel.</summary>
    public static string SubverenigingId(string vCode) => $"{vCode}-SUB";

    /// <summary>
    ///     The vereniging is an actief lid (status Actief and the geldigheidsperiode runs today) or the subvereniging of
    ///     the koepel. Both, like <c>NamensMachtiging</c>: the nightly job sets the status, so on the day a
    ///     lidmaatschap ends it can still be Actief, and on the day it starts still Gepland. What a koepel may read on
    ///     behalf of the vereniging depends on it; the status of the vereniging does not matter here.
    /// </summary>
    public static Expression<Func<KoepelrelatieDocument, bool>> IsActiefOp(DateOnly vandaag) =>
        relatie =>
            relatie.Actief
            && (relatie.Van == null || relatie.Van <= vandaag)
            && (relatie.Tot == null || relatie.Tot >= vandaag);

    /// <summary>The lists leden and subverenigingen only show an actieve vereniging, on top of <see cref="IsActiefOp" />.</summary>
    public static Expression<Func<KoepelrelatieDocument, bool>> VerenigingIsActief =>
        relatie => relatie.Verenigingsstatus == VerenigingStatus.Actief;
}
