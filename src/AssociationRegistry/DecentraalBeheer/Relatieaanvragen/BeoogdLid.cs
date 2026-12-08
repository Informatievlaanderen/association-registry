namespace AssociationRegistry.DecentraalBeheer.Relatieaanvragen;

using Exceptions;
using Framework;
using Vereniging;
using Vereniging.Subtypes.Subvereniging;

/// <summary>
///     The vereniging of a lidmaatschap, checked as it becomes lid: through a lidmaatschapsaanvraag (when it is ingediend
///     and when it is confirmed), or directly (a lidmaatschap that is added, or that had ended and runs again).
///     K6: a vereniging is lid of one or more koepels, or subvereniging of one koepel, never both. An open
///     subverenigingsaanvraag counts as the subvereniging it asks.
/// </summary>
public sealed class BeoogdLid
{
    private BeoogdLid(VCode vCode)
    {
        VCode = vCode;
    }

    public VCode VCode { get; }

    /// <summary>V4: not a subvereniging, and no open subverenigingsaanvraag, with any koepel.</summary>
    /// <param name="openRelatieaanvragen">The open relatieaanvragen of the vereniging.</param>
    public static BeoogdLid Create(VerenigingState vereniging, OpenRelatieaanvragen openRelatieaanvragen)
    {
        Throw<SubverenigingKanGeenLidWorden>.If(vereniging.Verenigingssubtype is SubverenigingSubtype);

        if (openRelatieaanvragen.Subverenigingsaanvraag is { } openSubverenigingsaanvraag)
            throw new VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden(openSubverenigingsaanvraag.AanvraagId);

        return new BeoogdLid(vereniging.VCode);
    }
}
