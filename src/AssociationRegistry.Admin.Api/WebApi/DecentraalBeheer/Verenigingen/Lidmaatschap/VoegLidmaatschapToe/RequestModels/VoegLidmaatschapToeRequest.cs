namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Lidmaatschap.VoegLidmaatschapToe.RequestModels;

using System.Runtime.Serialization;
using AssociationRegistry.Framework;
using AssociationRegistry.Vereniging;
using CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.VoegLidmaatschapToe;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Exceptions;

[DataContract]
public class VoegLidmaatschapToeRequest
{
    /// <summary>
    /// De vCode van de andere vereniging
    /// </summary>
    [DataMember]
    public string AndereVereniging { get; set; }

    /// <summary>
    /// De datum waarop de relatie actief wordt
    /// </summary>
    [DataMember]
    public DateOnly? Van { get; set; }

    /// <summary>
    /// De datum waarop de relatie niet meer actief wordt
    /// </summary>
    [DataMember]
    public DateOnly? Tot { get; set; }

    /// <summary>
    /// De externe identificatie voor het lidmaatschap
    /// </summary>
    [DataMember]
    public string? Identificatie { get; set; } = string.Empty;

    /// <summary>
    /// De externe beschrijving van het lidmaatschap
    /// </summary>
    [DataMember]
    public string? Beschrijving { get; set; } = string.Empty;

    /// <summary>
    ///     A lidmaatschap with the vereniging itself is refused here, before the koepel is loaded: the request alone tells.
    /// </summary>
    public VoegLidmaatschapToeCommand ToCommand(string vCode, string andereVerenigingNaam)
    {
        var vereniging = VCode.Create(vCode);
        var andereVereniging = VCode.Create(AndereVereniging);

        Throw<LidmaatschapMagNietVerwijzenNaarEigenVereniging>.If(vereniging == andereVereniging);

        return new VoegLidmaatschapToeCommand(
            vereniging,
            new ToeTeVoegenLidmaatschap(
                andereVereniging,
                andereVerenigingNaam,
                new Geldigheidsperiode(new GeldigVan(Van), new GeldigTot(Tot)),
                LidmaatschapIdentificatie.Create(Identificatie ?? string.Empty),
                LidmaatschapBeschrijving.Create(Beschrijving ?? string.Empty)
            )
        );
    }
}
