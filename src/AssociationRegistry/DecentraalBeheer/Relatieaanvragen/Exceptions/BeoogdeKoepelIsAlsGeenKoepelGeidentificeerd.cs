namespace AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;

using System.Runtime.Serialization;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using Resources;

[Serializable]
public class BeoogdeKoepelIsAlsGeenKoepelGeidentificeerd : DomainException
{
    public BeoogdeKoepelIsAlsGeenKoepelGeidentificeerd()
        : base(ExceptionMessages.BeoogdeKoepelIsAlsGeenKoepelGeidentificeerd) { }

    protected BeoogdeKoepelIsAlsGeenKoepelGeidentificeerd(SerializationInfo info, StreamingContext context)
        : base(info, context) { }
}
