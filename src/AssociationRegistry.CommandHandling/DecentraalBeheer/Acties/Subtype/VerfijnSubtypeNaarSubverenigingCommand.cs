namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Subtypes.Subvereniging;

/// <param name="VCode">The vereniging that becomes, or is, the subvereniging.</param>
/// <param name="SubverenigingVan">The koepel and the details of the subvereniging.</param>
/// <param name="HandelendeKoepel">
///     The vereniging from vr-namens: must be the koepel of the subvereniging. Null without vr-namens: a beheerder or a
///     process acts.
/// </param>
public record VerfijnSubtypeNaarSubverenigingCommand(
    VCode VCode,
    SubverenigingVanDto SubverenigingVan,
    HandelendeKoepel? HandelendeKoepel
) : IWijzigSubtypeCommand;
