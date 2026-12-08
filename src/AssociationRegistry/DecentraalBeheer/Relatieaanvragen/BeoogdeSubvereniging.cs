namespace AssociationRegistry.DecentraalBeheer.Relatieaanvragen;

using Exceptions;
using Framework;
using Vereniging;

/// <summary>
///     The vereniging that becomes subvereniging of a koepel: through a subverenigingsaanvraag (when it is ingediend and
///     when it is confirmed), or directly (the subtype becomes SUB of a koepel it is not yet subvereniging of).
///     K6 and K7: a vereniging is lid of one or more koepels, or subvereniging of one koepel, never both. An open
///     relatieaanvraag counts as the relatie it asks.
/// </summary>
public sealed class BeoogdeSubvereniging
{
    private BeoogdeSubvereniging(VCode vCode)
    {
        VCode = vCode;
    }

    public VCode VCode { get; }

    /// <summary>
    ///     V5 and K7, with any koepel: no lidmaatschap that has not ended (one that starts in the future too), no open
    ///     lidmaatschapsaanvraag, and no open subverenigingsaanvraag.
    /// </summary>
    /// <param name="openRelatieaanvragen">The open relatieaanvragen of the vereniging.</param>
    /// <param name="vandaag">To tell whether a lidmaatschap has ended.</param>
    public static BeoogdeSubvereniging Create(
        VerenigingState vereniging,
        OpenRelatieaanvragen openRelatieaanvragen,
        DateOnly vandaag
    )
    {
        Throw<VerenigingMetLidmaatschapKanGeenSubverenigingWorden>.If(
            vereniging.Lidmaatschappen.Any(lidmaatschap => lidmaatschap.IsNietBeeindigd(vandaag))
        );

        if (openRelatieaanvragen.Lidmaatschapsaanvragen.Count > 0)
            throw new VerenigingMetOpenLidmaatschapsaanvraagKanGeenSubverenigingWorden(
                openRelatieaanvragen.Lidmaatschapsaanvragen.Select(aanvraag => aanvraag.AanvraagId).ToArray()
            );

        if (openRelatieaanvragen.Subverenigingsaanvraag is { } openSubverenigingsaanvraag)
            throw new SubverenigingsaanvraagStaatAlOpen(openSubverenigingsaanvraag.AanvraagId);

        return new BeoogdeSubvereniging(vereniging.VCode);
    }
}
