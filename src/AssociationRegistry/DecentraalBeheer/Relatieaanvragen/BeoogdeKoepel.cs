namespace AssociationRegistry.DecentraalBeheer.Relatieaanvragen;

using Exceptions;
using Framework;
using Vereniging;

/// <summary>
///     The koepel of a relatieaanvraag, of a lidmaatschap or of a subvereniging: a KBO-vereniging. Whoever acts as koepel
///     (asks the relatie, confirms it, adds a lidmaatschap or makes a vereniging its subvereniging) must be identified as
///     koepel. A koepel that is only asked must not be identified as no koepel. Nothing is identified automatically: the
///     koepelstatus only changes through the koepelgegevens.
/// </summary>
public sealed class BeoogdeKoepel
{
    private BeoogdeKoepel(VCode vCode, string naam)
    {
        VCode = vCode;
        Naam = naam;
    }

    public VCode VCode { get; }

    /// <summary>The naam of the koepel, kept in the relatie on the vereniging when the relatieaanvraag is confirmed.</summary>
    public string Naam { get; }

    /// <summary>
    ///     The koepel asks the relatie, confirms the relatieaanvraag, gets a lidmaatschap, or makes a vereniging its
    ///     subvereniging: it must be identified as koepel.
    /// </summary>
    public static BeoogdeKoepel Create(VerenigingsBase koepel) => Create(koepel.CurrentState);

    /// <inheritdoc cref="Create(VerenigingsBase)" />
    public static BeoogdeKoepel Create(VerenigingState koepel)
    {
        Throw<BeoogdeKoepelMoetKboVerenigingZijn>.IfNot(Verenigingstype.IsKboVereniging(koepel.Verenigingstype.Code));
        Throw<BeoogdeKoepelIsNietAlsKoepelGeidentificeerd>.IfNot(koepel.Koepelgegevens.Koepelstatus.IsKoepel);

        return new BeoogdeKoepel(koepel.VCode, koepel.Naam);
    }

    /// <summary>
    ///     The vereniging asks the relatie: only a koepel that is identified as no koepel cannot be asked. With any other
    ///     koepelstatus it has to be identified as koepel before the relatieaanvraag can be confirmed.
    /// </summary>
    public static BeoogdeKoepel CreateAlsOntvanger(VerenigingState koepel)
    {
        Throw<BeoogdeKoepelMoetKboVerenigingZijn>.IfNot(Verenigingstype.IsKboVereniging(koepel.Verenigingstype.Code));
        Throw<BeoogdeKoepelIsAlsGeenKoepelGeidentificeerd>.If(koepel.Koepelgegevens.Koepelstatus.IsGeenKoepel);

        return new BeoogdeKoepel(koepel.VCode, koepel.Naam);
    }
}
