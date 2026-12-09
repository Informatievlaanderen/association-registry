namespace AssociationRegistry.Admin.Schema.Koepelrelaties;

using Constants;
using JasperFx;
using DomainKoepelstatus = DecentraalBeheer.Vereniging.Koepels.Koepelstatus;

/// <summary>
///     The koepelgegevens of every vereniging, with its naam and status. The relaties take their naam and status from
///     here: the events of a lidmaatschap only carry the naam of the other vereniging.
/// </summary>
public class KoepelgegevensDocument : IMetadata
{
    [Identity]
    public string VCode { get; set; } = null!;

    public string Naam { get; set; } = null!;

    /// <summary>One of <see cref="VerenigingStatus" />, like in the detail.</summary>
    public string Status { get; set; } = VerenigingStatus.Actief;

    public string Koepelstatus { get; set; } = DomainKoepelstatus.NietBepaald.Value;
    public bool PrivacyVerklaringGeaccepteerd { get; set; }

    /// <summary>The last event that changed this document.</summary>
    public Metadata Metadata { get; set; } = null!;
}
