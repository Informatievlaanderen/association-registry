namespace AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;

using Resources;

/// <summary>
///     vr-namens is the aanvrager, or no partij of the relatieaanvraag. Not a DomainException: it is answered with a
///     403, like <see cref="DecentraalBeheer.Vereniging.Koepels.Exceptions.NamensIsNietGemachtigdVoorVereniging" />.
/// </summary>
public class NamensIsNietDeOntvanger : Exception
{
    public NamensIsNietDeOntvanger()
        : base(ExceptionMessages.NamensIsNietDeOntvanger) { }
}
