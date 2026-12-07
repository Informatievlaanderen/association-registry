namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.ActualiseerLidmaatschapStatus;

/// <summary>
///     Sent by the job of the scheduled host for each lidmaatschap whose status changes today, through a durable
///     Postgres queue. The vCode is a plain string, like in the erkenningen commands: the handler makes the value object.
/// </summary>
public record ActualiseerLidmaatschapStatusCommand(string VCode, int LidmaatschapId);
