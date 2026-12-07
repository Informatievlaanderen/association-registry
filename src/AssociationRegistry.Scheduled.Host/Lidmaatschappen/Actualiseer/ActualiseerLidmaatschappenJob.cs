namespace AssociationRegistry.Scheduled.Host.Lidmaatschappen.Actualiseer;

using Infrastructure.Notifications;
using Integrations.Slack;
using Microsoft.Extensions.Logging;
using Quartz;

/// <summary>
///     Puts a command in the queue for every lidmaatschap whose status changes today: Gepland becomes Actief on the
///     van-datum, Actief becomes Verlopen the day after the tot-datum. A failure is reported in Slack: until the next run,
///     those lidmaatschappen keep their old status.
/// </summary>
public class ActualiseerLidmaatschappenJob(
    IActualiseerLidmaatschappenProcessor processor,
    INotifier notifier,
    ILogger<ActualiseerLidmaatschappenJob> logger
) : IJob
{
    public const string JobName = "actualiseer-lidmaatschappen-runner";

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            logger.LogInformation("{ServiceName} started", typeof(ActualiseerLidmaatschappenJob));

            await processor.ActualiseerLidmaatschappen(context.CancellationToken);

            logger.LogInformation("Automatisch actualiseren van lidmaatschappen: de commands staan in de queue.");
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Automatisch actualiseren van lidmaatschappen kon niet voltooid worden. {Message}",
                ex.Message
            );

            await notifier.Notify(new ActualiseerLidmaatschappenGefaald(ex));

            throw;
        }
    }
}
