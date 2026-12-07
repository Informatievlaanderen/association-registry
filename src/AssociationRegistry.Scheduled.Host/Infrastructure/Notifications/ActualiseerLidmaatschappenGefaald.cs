namespace AssociationRegistry.Scheduled.Host.Infrastructure.Notifications;

using AssociationRegistry.Integrations.Slack;

public class ActualiseerLidmaatschappenGefaald(Exception exception) : INotification
{
    public string Value => $"Het automatisch actualiseren van de lidmaatschappen is gefaald! {exception.Message}";
    public NotifyType Type => NotifyType.Failure;
}
