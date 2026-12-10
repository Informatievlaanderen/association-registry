namespace AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;

using Resources;

/// <summary>
///     The vereniging in vr-namens must be the koepel or the vereniging of the relatieaanvraag. Not a DomainException:
///     the request is valid for a partij, only vr-namens may not ask it, so it is answered with a 403, like
///     <see cref="NamensIsNietDeOntvanger" /> and <see cref="NamensIsNietDeAanvrager" />.
/// </summary>
public class AanvragerIsGeenPartijBijRelatieaanvraag : Exception
{
    public AanvragerIsGeenPartijBijRelatieaanvraag()
        : base(ExceptionMessages.AanvragerIsGeenPartijBijRelatieaanvraag) { }
}
