namespace AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;

using System.Runtime.Serialization;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using Resources;

/// <summary>Only a koepel has leden and subverenigingen to show.</summary>
[Serializable]
public class VerenigingIsGeenKoepel : DomainException
{
    public VerenigingIsGeenKoepel()
        : base(ExceptionMessages.VerenigingIsGeenKoepel) { }

    protected VerenigingIsGeenKoepel(SerializationInfo info, StreamingContext context)
        : base(info, context) { }
}
