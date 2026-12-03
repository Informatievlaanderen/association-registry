namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Subtype.RequestModels;

using System.Runtime.Serialization;
using AssociationRegistry.Vereniging;
using CommandHandling.DecentraalBeheer.Acties.Subtype;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Subtypes.Subvereniging;

[DataContract]
public class WijzigSubtypeRequest
{
    /// <summary>
    /// De code van het subtype vereniging
    ///     <br />
    ///     Mogelijke waarden:<br />
    ///     - FV<br />
    ///     - NB<br />
    ///     - SUB<br />
    /// </summary>
    [DataMember]
    public string Subtype { get; set; }

    /// <summary>
    /// De vCode van de andere vereniging.
    /// <para>Verplicht bij het verfijnen naar een subvereniging en verder enkel relevant bij het wijzigen van een subvereniging.</para>
    /// </summary>
    [DataMember(EmitDefaultValue = false)]
    public string? AndereVereniging { get; set; }

    /// <summary>
    /// De externe identificatie voor het lidmaatschap
    /// <para>Enkel relevant bij verfijnen naar of wijzigen van een subvereniging.</para>
    /// </summary>
    [DataMember(EmitDefaultValue = false)]
    public string? Identificatie { get; set; }

    /// <summary>
    /// De externe beschrijving van het lidmaatschap
    /// <para>Enkel relevant bij verfijnen naar of wijzigen van een subvereniging.</para>
    /// </summary>
    [DataMember(EmitDefaultValue = false)]
    public string? Beschrijving { get; set; }

    public VerfijnSubtypeNaarFeitelijkeVerenigingCommand ToVerfijnSubtypeNaarFeitelijkeVerenigingCommand(
        string vCodeAsString
    ) => new(VCode.Create(vCodeAsString));

    public ZetSubtypeTerugNaarNietBepaaldCommand ToZetSubtypeTerugNaarNietBepaaldCommand(string vCodeAsString) =>
        new(VCode.Create(vCodeAsString));

    /// <summary>
    ///     The value objects check the input before anything is loaded: with vr-namens, it must be the koepel in
    ///     andereVereniging.
    /// </summary>
    public VerfijnSubtypeNaarSubverenigingCommand ToWijzigSubtypeCommand(string vCodeAsString, VCode? namens)
    {
        var andereVereniging = AndereVereniging is null ? null : VCode.Create(AndereVereniging);

        return new(
            VCode.Create(vCodeAsString),
            new SubverenigingVanDto(
                andereVereniging,
                Identificatie is null ? null : SubverenigingIdentificatie.Create(Identificatie),
                Beschrijving is null ? null : SubverenigingBeschrijving.Create(Beschrijving)
            ),
            namens is null ? null : HandelendeKoepel.Create(namens, andereVereniging)
        );
    }
}
