namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Koepels.ResponseModels;

using System.Runtime.Serialization;

/// <summary>De koepelgegevens van een koepel, met haar leden en subverenigingen</summary>
[DataContract]
public class KoepelgegevensResponse
{
    /// <summary>De vCode van de koepel</summary>
    [DataMember(Name = "vCode")]
    public string VCode { get; init; } = null!;

    /// <summary>
    ///     De status van de koepel, zoals in het detail.
    ///     <br />
    ///     Mogelijke waarden:<br />
    ///     - Actief<br />
    ///     - Gestopt<br />
    ///     - Dubbel<br />
    /// </summary>
    [DataMember(Name = "status")]
    public string Status { get; init; } = null!;

    /// <summary>De koepelgegevens</summary>
    [DataMember(Name = "koepelgegevens")]
    public KoepelgegevensMetRelaties Koepelgegevens { get; init; } = null!;
}

/// <summary>De koepelgegevens, met de leden en subverenigingen van de koepel</summary>
[DataContract]
public class KoepelgegevensMetRelaties
{
    /// <summary>Geeft aan of de vereniging zich als koepel identificeert. Hier altijd Koepel.</summary>
    [DataMember(Name = "koepelstatus")]
    public string Koepelstatus { get; init; } = null!;

    /// <summary>Geeft aan of de koepel de privacyverklaring en de toelatingsvoorwaarden heeft geaccepteerd.</summary>
    [DataMember(Name = "privacyVerklaringGeaccepteerd")]
    public bool PrivacyVerklaringGeaccepteerd { get; init; }

    /// <summary>
    ///     De actieve verenigingen met een actief lidmaatschap bij de koepel. Een gestopte of als dubbel gemarkeerde
    ///     vereniging staat er niet in.
    /// </summary>
    [DataMember(Name = "leden")]
    public KoepelrelatieResponse[] Leden { get; init; } = [];

    /// <summary>
    ///     De actieve subverenigingen van de koepel. Een gestopte of als dubbel gemarkeerde vereniging staat er niet in.
    /// </summary>
    [DataMember(Name = "subverenigingen")]
    public KoepelrelatieResponse[] Subverenigingen { get; init; } = [];
}

/// <summary>Een lid of een subvereniging van een koepel</summary>
[DataContract]
public class KoepelrelatieResponse
{
    /// <summary>De vCode van de vereniging</summary>
    [DataMember(Name = "vCode")]
    public string VCode { get; init; } = null!;

    /// <summary>De naam van de vereniging</summary>
    [DataMember(Name = "naam")]
    public string Naam { get; init; } = null!;
}
