namespace AssociationRegistry.DecentraalBeheer.Vereniging.Subtypes.Subvereniging;

using Framework;
using Koepels.Exceptions;

/// <summary>
///     The vereniging from vr-namens that makes a vereniging its subvereniging, or changes that subvereniging: it must be
///     the koepel. A koepel in the request is checked here, before anything is loaded. Without one, the vereniging checks
///     it against the koepel it is already a subvereniging of. Otherwise a 403, as for every refusal of vr-namens.
/// </summary>
public sealed record HandelendeKoepel
{
    private HandelendeKoepel(VCode vCode)
    {
        VCode = vCode;
    }

    public VCode VCode { get; }

    /// <param name="namens">The vCode from vr-namens.</param>
    /// <param name="gevraagdeKoepel">The andereVereniging of the request, if any.</param>
    public static HandelendeKoepel Create(VCode namens, VCode? gevraagdeKoepel)
    {
        Throw<NamensIsNietGemachtigdVoorVereniging>.If(gevraagdeKoepel is not null && namens != gevraagdeKoepel);

        return new HandelendeKoepel(namens);
    }
}
