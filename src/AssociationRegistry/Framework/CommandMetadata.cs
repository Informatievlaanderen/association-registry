namespace AssociationRegistry.Framework;

using DecentraalBeheer.Vereniging;
using EventMetadata;
using NodaTime;

/// <param name="Namens">
///     The vereniging from vr-namens, on whose behalf the command is done. Without one, a beheerder or a process acts.
/// </param>
public record CommandMetadata(
    string Initiator,
    Instant Tijdstip,
    Guid CorrelationId,
    long? ExpectedVersion = null,
    EventMetadataCollection? AdditionalMetadata = null,
    VCode? Namens = null
)
{
    public static CommandMetadata ForDigitaalVlaanderenProcess =>
        new(WellknownOvoNumbers.DigitaalVlaanderenOvoNumber, SystemClock.Instance.GetCurrentInstant(), Guid.NewGuid());
};
