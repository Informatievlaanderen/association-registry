namespace AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;

using System.Runtime.Serialization;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using Resources;

/// <summary>vr-namens is not the koepel the vereniging becomes, or is, a subvereniging of.</summary>
[Serializable]
public class NamensIsNietDeKoepelVanDeSubvereniging : DomainException
{
    public NamensIsNietDeKoepelVanDeSubvereniging()
        : base(ExceptionMessages.NamensIsNietDeKoepelVanDeSubvereniging) { }

    protected NamensIsNietDeKoepelVanDeSubvereniging(SerializationInfo info, StreamingContext context)
        : base(info, context) { }
}
