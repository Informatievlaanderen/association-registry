namespace AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;

using System.Runtime.Serialization;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using Resources;

[Serializable]
public class KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden : DomainException
{
    public KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden()
        : base(
            string.Format(
                ExceptionMessages.KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden,
                Koepelstatus.Labels.NietBepaald,
                Koepelstatus.Labels.Onbekend
            )
        ) { }

    protected KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden(SerializationInfo info, StreamingContext context)
        : base(info, context) { }
}
