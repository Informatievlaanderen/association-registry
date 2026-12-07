namespace AssociationRegistry.Scheduled.Host;

using System.Net;
using Amazon.S3;
using Bewaartermijnen;
using CommandHandling.Bewaartermijnen.Acties.Verlopen;
using CommandHandling.DecentraalBeheer.Acties.Erkenningen.ActiveerErkenning;
using CommandHandling.DecentraalBeheer.Acties.Erkenningen.VerloopErkenning;
using CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.ActualiseerLidmaatschapStatus;
using CommandHandling.DecentraalBeheer.Acties.Relatieaanvragen.VervalRelatieaanvraag;
using DecentraalBeheer.Relatieaanvragen;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Geotags;
using DubbelBeheer;
using Erkenningen.Activeer;
using Erkenningen.Verloop;
using EventStore.ConflictResolution;
using Framework;
using Infrastructure.Extensions;
using Infrastructure.MartenSetup;
using Infrastructure.Metrics;
using Infrastructure.Program.WebApplicationBuilder;
using Integrations.Slack;
using JasperFx;
using Lidmaatschappen.Actualiseer;
using MartenDb.BankrekeningnummerPersoonsgegevens;
using MartenDb.Relatieaanvragen;
using MartenDb.Store;
using MartenDb.Transformers;
using MartenDb.VertegenwoordigerPersoonsgegevens;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NodaTime;
using OpenTelemetry.Extensions;
using Persoonsgegevens;
using PowerBi;
using PowerBi.Exporters;
using Quartz;
using Queries;
using Relatieaanvragen.Verval;
using Serilog;
using Serilog.Debugging;
using WebApi.Schedulers;
using HealthStatus = Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus;
using IClock = Framework.IClock;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = CreateBuilder(args);
        var app = BuildApp(builder);

        await app.RunJasperFxCommands(args);
    }

    private static WebApplicationBuilder CreateBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder
            .Configuration.AddJsonFile("appsettings.json")
            .AddJsonFile(
                $"appsettings.{builder.Environment.EnvironmentName.ToLowerInvariant()}.json",
                optional: true,
                reloadOnChange: false
            )
            .AddJsonFile(
                $"appsettings.{Environment.MachineName.ToLowerInvariant()}.json",
                optional: true,
                reloadOnChange: false
            )
            .AddEnvironmentVariables()
            .AddCommandLine(args);

        SelfLog.Enable(Console.WriteLine);
        ConfigureServices(builder);

        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Listen(IPAddress.Any, 11012);
        });

        builder.Host.ApplyJasperFxExtensions();

        builder.Services.ConfigureRequestLocalization().AddMvc().AddDataAnnotationsLocalization();

        builder.Services.AddHealthChecks();

        builder.Host.UseConsoleLifetime();

        return builder;
    }

    private static WebApplication BuildApp(WebApplicationBuilder builder)
    {
        var app = builder.Build();

        app.AddScheduleEndpoints();

        ConfigureHealtChecks(app);
        ConfigureLifetimeHooks(app);

        return app;
    }

    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        var services = builder.Services;

        var postgreSqlOptions = builder.Configuration.GetPostgreSqlOptions();
        var bewaartermijnOptions = builder.Configuration.GetBewaartermijnenOptions();
        var powerBiExportOptions = builder.Configuration.GetPowerBiExportOptions();
        var activeerErkenningenOptions = builder.Configuration.GetActiveerErkenningenOptions();
        var verloopErkenningenOptions = builder.Configuration.GetVerloopErkenningenOptions();
        var vervalRelatieaanvragenOptions = builder.Configuration.GetVervalRelatieaanvragenOptions();
        var actualiseerLidmaatschappenOptions = builder.Configuration.GetActualiseerLidmaatschappenOptions();
        var dubbelImportOptions = builder.Configuration.GetDubbelImportOptions();

        builder.ConfigureOpenTelemetry(new ScheduledHostInstrumentation());
        services.AddMarten(postgreSqlOptions).AddWolverine(postgreSqlOptions);

        services
            .AddQuartz(q =>
            {
                var bewaartermijnPurgeRunner = new JobKey(ExpiredBewaartermijnJob.JobName);
                q.AddJob<ExpiredBewaartermijnJob>(opts => opts.WithIdentity(bewaartermijnPurgeRunner));
                q.AddTrigger(opts => opts.ForJob(bewaartermijnPurgeRunner).WithCronSchedule(bewaartermijnOptions.Cron));
            })
            .AddQuartz(q =>
            {
                var powerBiExportJob = new JobKey(PowerBiExportJob.JobName);
                q.AddJob<PowerBiExportJob>(opts => opts.WithIdentity(powerBiExportJob));
                q.AddTrigger(opts => opts.ForJob(powerBiExportJob).WithCronSchedule(powerBiExportOptions.Cron));
            })
            .AddQuartz(q =>
            {
                var erkenningenActivatieJob = new JobKey(ActiveerErkenningenJob.JobName);
                q.AddJob<ActiveerErkenningenJob>(opts => opts.WithIdentity(erkenningenActivatieJob));

                q.AddTrigger(opts =>
                    opts.ForJob(erkenningenActivatieJob)
                        .WithCronSchedule(
                            activeerErkenningenOptions.Cron,
                            schedule => schedule.InTimeZone(TimeZoneInfo.Utc)
                        )
                );
            })
            .AddQuartz(q =>
            {
                var erkenningenVerloopJob = new JobKey(VerloopErkenningenJob.JobName);
                q.AddJob<VerloopErkenningenJob>(opts => opts.WithIdentity(erkenningenVerloopJob));

                q.AddTrigger(opts =>
                    opts.ForJob(erkenningenVerloopJob)
                        .WithCronSchedule(
                            verloopErkenningenOptions.Cron,
                            schedule => schedule.InTimeZone(TimeZoneInfo.Utc)
                        )
                );
            })
            .AddQuartz(q =>
            {
                var relatieaanvragenVervalJob = new JobKey(VervalRelatieaanvragenJob.JobName);
                q.AddJob<VervalRelatieaanvragenJob>(opts => opts.WithIdentity(relatieaanvragenVervalJob));

                q.AddTrigger(opts =>
                    opts.ForJob(relatieaanvragenVervalJob)
                        .WithCronSchedule(
                            vervalRelatieaanvragenOptions.Cron,
                            schedule => schedule.InTimeZone(TimeZoneInfo.Utc)
                        )
                );
            })
            .AddQuartz(q =>
            {
                var lidmaatschappenActualiseerJob = new JobKey(ActualiseerLidmaatschappenJob.JobName);
                q.AddJob<ActualiseerLidmaatschappenJob>(opts => opts.WithIdentity(lidmaatschappenActualiseerJob));

                q.AddTrigger(opts =>
                    opts.ForJob(lidmaatschappenActualiseerJob)
                        .WithCronSchedule(
                            actualiseerLidmaatschappenOptions.Cron,
                            schedule => schedule.InTimeZone(TimeZoneInfo.Utc)
                        )
                );
            });

        services.AddQuartz(q =>
        {
            // Wordt enkel via een HTTP-trigger vanuit de Admin.Api gestart, dus zonder cron.
            q.AddJob<IngestDubbelBeheerJob>(opts =>
                opts.WithIdentity(new JobKey(IngestDubbelBeheerJob.JobName)).StoreDurably()
            );
        });

        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
        });

        services
            .AddSingleton(postgreSqlOptions)
            .AddSingleton<NodaTime.IClock>(SystemClock.Instance)
            .AddSingleton<IAmazonS3>(sp =>
                dubbelImportOptions.UseLocalStack
                    ? new AmazonS3Client(
                        new Amazon.Runtime.BasicAWSCredentials(accessKey: "dummy", secretKey: "dummy"),
                        new AmazonS3Config
                        {
                            ServiceURL = "http://127.0.0.1:4566",
                            ForcePathStyle = true,
                            UseHttp = true,
                        }
                    )
                    : new AmazonS3Client()
            )
            .AddSingleton(sp => PowerBiExporters.Create(sp, powerBiExportOptions))
            .AddSingleton(sp => PowerBiDubbelDetectieExporters.Create(sp, powerBiExportOptions))
            .AddSingleton<IEventPostConflictResolutionStrategy[]>([new AddressMatchConflictResolutionStrategy()])
            .AddSingleton<IEventPreConflictResolutionStrategy[]>([new AddressMatchConflictResolutionStrategy()])
            .AddSingleton<EventConflictResolver>()
            .AddSingleton(new SlackWebhook(bewaartermijnOptions.SlackWebhook))
            .AddSingleton(dubbelImportOptions)
            .AddSingleton<IClock, Clock>()
            .AddSingleton(TimeProvider.System)
            .AddScoped<IDubbelImportLineProcessor, DubbelImportLineProcessor>()
            .AddScoped<IDubbelImportReportGenerator, S3DubbelImportReportGenerator>()
            .AddScoped<DubbelImportIngestor>()
            .AddScoped<IEventStore, EventStore>()
            .AddScoped<IAggregateSession, AggregateSession>()
            .AddScoped<IVerenigingStateQueryService, VerenigingStateQueryService>()
            .AddScoped<IGeotagsService, GeotagsService>()
            .AddScoped<IVertegenwoordigerPersoonsgegevensRepository, VertegenwoordigerPersoonsgegevensRepository>()
            .AddScoped<IVertegenwoordigerPersoonsgegevensQuery, VertegenwoordigerPersoonsgegevensQuery>()
            .AddScoped<IBankrekeningnummerPersoonsgegevensRepository, BankrekeningnummerPersoonsgegevensRepository>()
            .AddScoped<IBankrekeningnummerPersoonsgegevensQuery, BankrekeningnummerPersoonsgegevensQuery>()
            .AddScoped<PersoonsgegevensEventTransformers>()
            .AddScoped<IPersoonsgegevensProcessor, PersoonsgegevensProcessor>()
            .AddScoped<ActiveerErkenningCommandHandler>()
            .AddScoped<IErkenningenActivatieProcessor, ActiveerErkenningenProcessor>()
            .AddScoped<ITeActiverenErkenningenQuery, TeActiverenErkenningenQuery>()
            .AddScoped<VerloopErkenningCommandHandler>()
            .AddScoped<IVerloopErkenningenProcessor, VerloopErkenningenProcessor>()
            .AddScoped<ITeVerlopenErkenningenQuery, TeVerlopenErkenningenQuery>()
            .AddScoped<IRelatieaanvraagRepository, RelatieaanvraagRepository>()
            .AddScoped<VervalRelatieaanvraagCommandHandler>()
            .AddScoped<IVervalRelatieaanvragenProcessor, VervalRelatieaanvragenProcessor>()
            .AddScoped<ITeVervallenRelatieaanvragenQuery, TeVervallenRelatieaanvragenQuery>()
            .AddScoped<ActualiseerLidmaatschapStatusCommandHandler>()
            .AddScoped<IActualiseerLidmaatschappenProcessor, ActualiseerLidmaatschappenProcessor>()
            .AddScoped<ITeActualiserenLidmaatschappenQuery, TeActualiserenLidmaatschappenQuery>()
            .AddScoped<VerloopBewaartermijnCommandHandler>()
            .AddScoped<IVerlopenBewaartermijnenProcessor, VerlopenBewaartermijnenProcessor>()
            .AddScoped<IVerlopenBewaartermijnQuery, VerlopenBewaartermijnQuery>()
            .AddScoped<INotifier, SlackNotifier>();
    }

    private static void ConfigureHealtChecks(WebApplication app)
    {
        var healthCheckOptions = new HealthCheckOptions
        {
            AllowCachingResponses = false,

            ResultStatusCodes =
            {
                [HealthStatus.Healthy] = StatusCodes.Status200OK,
                [HealthStatus.Degraded] = StatusCodes.Status200OK,
                [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
            },

            ResponseWriter = (httpContext, healthReport) =>
            {
                httpContext.Response.ContentType = "application/json";

                var json = new JObject(
                    new JProperty(name: "status", healthReport.Status.ToString()),
                    new JProperty(name: "totalDuration", healthReport.TotalDuration.ToString()),
                    new JProperty(
                        name: "results",
                        new JObject(
                            healthReport.Entries.Select(pair => new JProperty(
                                pair.Key,
                                new JObject(
                                    new JProperty(name: "status", pair.Value.Status.ToString()),
                                    new JProperty(name: "duration", pair.Value.Duration),
                                    new JProperty(name: "description", pair.Value.Description),
                                    new JProperty(name: "exception", pair.Value.Exception?.Message),
                                    new JProperty(
                                        name: "data",
                                        new JObject(pair.Value.Data.Select(p => new JProperty(p.Key, p.Value)))
                                    )
                                )
                            ))
                        )
                    )
                );

                return httpContext.Response.WriteAsync(json.ToString(Formatting.Indented));
            },
        };

        app.UseHealthChecks(path: "/health", healthCheckOptions);
    }

    private static void ConfigureLifetimeHooks(WebApplication app)
    {
        app.Lifetime.ApplicationStarted.Register(() => Log.Information("Scheduled Host Application started"));

        app.Lifetime.ApplicationStopping.Register(() =>
        {
            Log.Information("Scheduled Host Application stopping");
            Log.CloseAndFlush();
        });

        Console.CancelKeyPress += (_, eventArgs) =>
        {
            app.Lifetime.StopApplication();

            // Don't terminate the process immediately, wait for the Main thread to exit gracefully.
            eventArgs.Cancel = true;
        };
    }
}
