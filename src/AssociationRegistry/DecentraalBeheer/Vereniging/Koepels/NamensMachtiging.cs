namespace AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;

using Exceptions;
using Framework;

/// <summary>
///     The vereniging from vr-namens may act on a vereniging when it is that vereniging, or when it is its koepel:
///     identified as koepel, with an accepted privacyverklaring, not gestopt, and the vereniging is its subvereniging or has an
///     actief lidmaatschap with it: status Actief and the geldigheidsperiode runs today. Both: the nightly job sets the
///     status, so on the day a lidmaatschap ends it can still be Actief, and on the day it starts still Gepland.
/// </summary>
public sealed class NamensMachtiging
{
    private NamensMachtiging(VCode namens, VCode vereniging)
    {
        Namens = namens;
        Vereniging = vereniging;
    }

    public VCode Namens { get; }
    public VCode Vereniging { get; }

    /// <param name="namens">The vereniging from vr-namens.</param>
    /// <param name="vereniging">The vereniging the command changes.</param>
    public static NamensMachtiging Create(VerenigingsBase namens, VerenigingsBase vereniging, DateOnly vandaag) =>
        Create(namens.CurrentState, vereniging.CurrentState, vandaag);

    public static NamensMachtiging Create(VerenigingState namens, VerenigingState vereniging, DateOnly vandaag)
    {
        if (namens.VCode == vereniging.VCode)
            return new NamensMachtiging(namens.VCode, vereniging.VCode);

        Throw<NamensIsNietGemachtigdVoorVereniging>.IfNot(KanHandelenAlsKoepel(namens));
        Throw<NamensIsNietGemachtigdVoorVereniging>.IfNot(IsLidOfSubverenigingVan(vereniging, namens.VCode, vandaag));

        return new NamensMachtiging(namens.VCode, vereniging.VCode);
    }

    /// <summary>
    ///     The vereniging from vr-namens can act for its leden and subverenigingen: identified as koepel, with an
    ///     accepted privacyverklaring, and not gestopt. A gestopte vereniging can still act for itself.
    /// </summary>
    public static bool KanHandelenAlsKoepel(VerenigingState namens) =>
        namens.Koepelgegevens.Koepelstatus.IsKoepel
        && namens.Koepelgegevens.PrivacyVerklaringGeaccepteerd
        && !namens.IsGestopt;

    private static bool IsLidOfSubverenigingVan(VerenigingState vereniging, VCode koepel, DateOnly vandaag) =>
        vereniging.Verenigingssubtype?.IsSubverenigingVan(koepel) == true
        || vereniging.Lidmaatschappen.Any(lidmaatschap =>
            lidmaatschap.AndereVereniging == koepel
            && lidmaatschap.Status == LidmaatschapStatus.Actief
            && lidmaatschap.Geldigheidsperiode.OverlapsWith(vandaag)
        );
}
