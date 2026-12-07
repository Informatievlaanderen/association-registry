namespace AssociationRegistry.Scheduled.Host.Lidmaatschappen.Actualiseer;

/// <summary>In UTC, like the other days in VR. Early: until the job ran, a lidmaatschap keeps the status of yesterday.</summary>
public class ActualiseerLidmaatschappenOptions
{
    public string Cron { get; set; } = "0 0 1 * * ?";
}
