namespace AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;

using Resources;

/// <summary>
///     The vereniging from vr-namens may not act on the vereniging. Not a DomainException: it is answered with a 403,
///     and with one message for every reason, so it does not tell anything about the other vereniging.
/// </summary>
public class NamensIsNietGemachtigdVoorVereniging : Exception
{
    public NamensIsNietGemachtigdVoorVereniging()
        : base(ExceptionMessages.NamensIsNietGemachtigdVoorVereniging) { }
}
