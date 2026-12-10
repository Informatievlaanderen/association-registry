namespace AssociationRegistry.Admin.Api;

using System.Diagnostics.Metrics;
using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Net.Mime;
using System.Reflection;
using System.Text;
using Adapters.DuplicateVerenigingDetectionService;
using Amazon;
using Amazon.Runtime;
using Amazon.SQS;
using Asp.Versioning.ApplicationModels;
using AssociationRegistry.Integrations.Magda;
using AssociationRegistry.OpenTelemetry.Metrics;
using AssociationRegistry.OpenTelemetry.Middleware;
using Be.Vlaanderen.Basisregisters.Api;
using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using Be.Vlaanderen.Basisregisters.Api.Localization;
using Be.Vlaanderen.Basisregisters.AspNetCore.Mvc.Formatters.Json;
using Be.Vlaanderen.Basisregisters.AspNetCore.Mvc.Logging;
using Be.Vlaanderen.Basisregisters.AspNetCore.Mvc.Middleware;
using Be.Vlaanderen.Basisregisters.AspNetCore.Swagger.ReDoc;
using Be.Vlaanderen.Basisregisters.BasicApiProblem;
using Be.Vlaanderen.Basisregisters.Middleware.AddProblemJsonHeader;
using CommandHandling.DecentraalBeheer.Acties.DubbelDetectie;
using CommandHandling.DecentraalBeheer.Acties.Locaties.ProbeerAdresTeMatchen;
using CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingUitKbo;
using CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingZonderEigenRechtspersoonlijkheid.DuplicateVerenigingDetection;
using CommandHandling.Grar.GrarUpdates.Fusies;
using CommandHandling.Grar.GrarUpdates.Fusies.TeHeradresserenLocaties;
using CommandHandling.Grar.GrarUpdates.Fusies.TeOntkoppelenLocaties;
using CommandHandling.Grar.GrarUpdates.Hernummering;
using CommandHandling.Grar.GrarUpdates.LocatieFinder;
using CommandHandling.MagdaSync.SyncKsz;
using CommandHandling.MagdaSync.SyncKsz.Queries;
using DecentraalBeheer.Relatieaanvragen;
using DecentraalBeheer.Relatieaanvragen.Exceptions;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.DubbelDetectie;
using DecentraalBeheer.Vereniging.Geotags;
using DecentraalBeheer.Vereniging.Koepels.Exceptions;
using Elastic.Clients.Elasticsearch;
using Events;
using EventStore;
using EventStore.ConflictResolution;
using FluentValidation;
using Formats;
using Framework;
using Grar;
using Grar.AdresMatch;
using Grar.NutsLau;
using HostedServices.GrarKafkaConsumer.Finders;
using HostedServices.GrarKafkaConsumer.Kafka;
using HostedServices.InitialRegistreerInschrijvingVertegenwoordigers;
using Hosts;
using Hosts.Configuration;
using Hosts.Configuration.ConfigurationBindings;
using IdentityModel.AspNetCore.OAuth2Introspection;
using Infrastructure;
using Infrastructure.CommandMiddleware;
using Infrastructure.ExceptionHandlers;
using Infrastructure.Extensions;
using Infrastructure.HttpClients;
using Infrastructure.Json;
using Infrastructure.MartenSetup;
using Infrastructure.Metrics;
using Infrastructure.WebApi;
using Infrastructure.WebApi.Middleware;
using Infrastructure.WebApi.ResponseWriter;
using Infrastructure.WebApi.Security;
using Infrastructure.WebApi.Swagger;
using Infrastructure.Wolverine;
using Integrations.Grar.AdresMatch;
using Integrations.Grar.Clients;
using Integrations.Grar.NutsLau;
using Integrations.Ipdc.Clients;
using Integrations.Ipdc.Options;
using Integrations.Magda.CallReferences;
using Integrations.Magda.Onderneming;
using Integrations.Magda.Persoon;
using Integrations.Magda.Persoon.Validation;
using Integrations.Slack;
using Integrations.Wegwijs.Clients;
using Integrations.Wegwijs.Options;
using Integrations.Wegwijs.Services;
using JasperFx;
using Magda.Kbo;
using Magda.Persoon;
using Marten;
using MartenDb.BankrekeningnummerPersoonsgegevens;
using MartenDb.Relatieaanvragen;
using MartenDb.Store;
using MartenDb.Transformers;
using MartenDb.VCodeGeneration;
using MartenDb.VertegenwoordigerPersoonsgegevens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using OpenTelemetry.Extensions;
using OpenTelemetry.Metrics;
using Persoonsgegevens;
using Queries;
using Schema.Detail;
using Schema.Historiek;
using Schema.Koepelrelaties;
using Schema.Relatieaanvragen;
using Serilog;
using Serilog.Debugging;
using Vereniging;
using Weasel.Core.Migrations;
using WebApi.Administratie.Sync;
using WebApi.Relatieaanvragen;
using WebApi.Verenigingen;
using WebApi.Verenigingen.Detail;
using WebApi.Verenigingen.Historiek;
using WebApi.Verenigingen.Koepels;
using WebApi.Verenigingen.SequenceGuarding;
using Wegwijs;
using Wolverine.Http;
using Environment = Environment;
using HealthStatus = Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus;
using IExceptionHandler = Be.Vlaanderen.Basisregisters.Api.Exceptions.IExceptionHandler;
using ProblemDetailsOptions = Be.Vlaanderen.Basisregisters.BasicApiProblem.ProblemDetailsOptions;

public class Program
{
    private const string AdminGlobalPolicyName = "Admin Global";
    public const string SuperAdminPolicyName = "Super Admin";

    public static async Task Main(string[] args)
    {
        AWSConfigs.AWSRegion = RegionEndpoint.EUWest1.SystemName;

        var builder = WebApplication.CreateBuilder(
            new WebApplicationOptions
            {
                Args = args,
                ContentRootPath = Directory.GetCurrentDirectory(),
                WebRootPath = "wwwroot",
            }
        );

        LoadConfiguration(builder: builder, args: args);

        SelfLog.Enable(Console.WriteLine);

        ConfigureEncoding();
        ConfigureJsonSerializerSettings();
        ConfigureAppDomainExceptions();

        ConfigureKestrel(builder);
        ConfigureWebHost(builder);
        ConfigureServices(builder);

        builder.Host.ApplyJasperFxExtensions();
        //builder.Host.UseLamar();

        builder.AddWolverine();
        ConfigureHostedServices(builder);

        var app = builder.Build();

        app.UseRequestLocalization();
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseReDoc(opt =>
        {
            opt.RoutePrefix = "docs";
            opt.SpecUrl = "/docs/v1/docs.json";
            opt.FooterVersion = Assembly.GetExecutingAssembly().GetVersionText();
        });

        if (ProgramArguments.IsCodeGen(args))
        {
            await app.RunJasperFxCommands(args);

            return;
        }

        var logger = app.Services.GetRequiredService<ILogger<Program>>();

        await WaitFor.PostGreSQLToBecomeAvailable(
            logger: logger,
            app.Configuration.GetPostgreSqlOptionsSection().GetConnectionString()
        );

        GlobalStringLocalizer.Instance = new GlobalStringLocalizer(app.Services);

        app.ConfigureDevelopmentEnvironment().UseCors(StartupConstants.AllowSpecificOrigin);

        // Deze volgorde is belangrijk ! DKW
        app.UseMiddleware<ProblemDetailsMiddleware>();
        ConfigureExceptionHandler(app);
        ConfigureMiddleware(app);

        app.UseMiddleware<AddProblemJsonHeaderMiddleware>();

        ConfigureHealtChecks(app);
        ConfigureRequestLocalization(app);
        app.ConfigureAdminApiSwagger();

        app.UseApiVersionUsageMetrics(ApiVersionMetrics.Apis.Admin);

        // Deze volgorde is belangrijk ! DKW
        app.UseRouting()
            .UseAuthentication()
            .UseAuthorization()
            .UseEndpoints(routeBuilder =>
            {
                routeBuilder.MapControllers().RequireAuthorization(AdminGlobalPolicyName);

                routeBuilder
                    .MapDeadLettersEndpoints()
                    .RequireAuthorization(SuperAdminPolicyName)
                    .ExcludeFromDescription();
            });

        ConfigureLifetimeHooks(app);

        await RunPreStartupTasks(app: app, logger: logger);

        await WaitFor.ElasticSearchToBecomeAvailable(
            app.Services.GetRequiredService<ElasticsearchClient>(),
            app.Services.GetRequiredService<ILogger<Program>>()
        );

        await app.RunJasperFxCommands(args);
    }

    private static async Task RunPreStartupTasks(WebApplication app, ILogger<Program> logger)
    {
        await RegistreerOntbrekendeInschrijvingen(app: app, logger: logger);
        await LogPendingDatabaseChanges(app: app, logger: logger);
        await LogBankrekeningnummerWerdGevalideerdZonderPersoonsgegevensExists(app: app, logger: logger);
    }

    private static async Task LogBankrekeningnummerWerdGevalideerdZonderPersoonsgegevensExists(
        WebApplication app,
        ILogger<Program> logger
    )
    {
        // TODO This method may be removed in the future once we know that this event does not occur in the test environment
        using var scope = app.Services.CreateScope();
        await using var session = scope.ServiceProvider.GetRequiredService<IDocumentSession>();

        var @event = await session
            .Events.QueryRawEventDataOnly<BankrekeningnummerWerdGevalideerdZonderPersoonsgegevens>()
            .FirstOrDefaultAsync();

        if (@event is null)
        {
            logger.LogInformation(
                "✅ No obsolete events found of type {eventName}",
                nameof(BankrekeningnummerWerdGevalideerdZonderPersoonsgegevens)
            );
        }
        else
        {
            logger.LogWarning(
                "⚠️ Obsolete events found of type {eventName}",
                nameof(BankrekeningnummerWerdGevalideerdZonderPersoonsgegevens)
            );
        }
    }

    private static async Task LogPendingDatabaseChanges(WebApplication app, ILogger<Program> logger)
    {
        using var scope = app.Services.CreateScope();
        await using var session = scope.ServiceProvider.GetRequiredService<IDocumentSession>();

        try
        {
            await session.DocumentStore.Storage.Database.AssertDatabaseMatchesConfigurationAsync();
            logger.LogInformation("✅ MartenDb Schema is up to date");
        }
        catch (DatabaseValidationException ex)
        {
            logger.LogWarning(message: "⚠️ MartenDb Schema has pending changes: {Changes}", ex.Message);
        }
    }

    private static async Task RegistreerOntbrekendeInschrijvingen(WebApplication app, ILogger<Program> logger)
    {
        using var scope = app.Services.CreateScope();

        try
        {
            var registreerInschrijvinCatchupService =
                scope.ServiceProvider.GetRequiredService<IMagdaRegistreerInschrijvingCatchupService>();

            await registreerInschrijvinCatchupService.RegistreerInschrijvingVoorVerenigingenMetRechtspersoonlijkheidDieNogNietIngeschrevenZijn();
        }
        catch (Exception ex)
        {
            logger.LogWarning($"MAGDA Catchup Service: Fout bij het opstarten! ({ex.Message})");
        }
    }

    private static void ConfigureRequestLocalization(WebApplication app)
    {
        var requestLocalizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;

        app.UseRequestLocalization(requestLocalizationOptions);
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
                                name: pair.Key,
                                new JObject(
                                    new JProperty(name: "status", pair.Value.Status.ToString()),
                                    new JProperty(name: "duration", content: pair.Value.Duration),
                                    new JProperty(name: "description", content: pair.Value.Description),
                                    new JProperty(name: "exception", content: pair.Value.Exception?.Message),
                                    new JProperty(
                                        name: "data",
                                        new JObject(
                                            pair.Value.Data.Select(p => new JProperty(name: p.Key, content: p.Value))
                                        )
                                    )
                                )
                            ))
                        )
                    )
                );

                return httpContext.Response.WriteAsync(json.ToString(Formatting.Indented));
            },
        };

        app.UseHealthChecks(path: "/health", options: healthCheckOptions);
    }

    private static void ConfigureExceptionHandler(WebApplication app)
    {
        var problemDetailsHelper = app.Services.GetRequiredService<ProblemDetailsHelper>();
        var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger<ApiExceptionHandler>();

        var exceptionHandler = new ExceptionHandler(
            logger: logger,
            Array.Empty<ApiProblemDetailsExceptionMapping>(),
            new IExceptionHandler[]
            {
                new BadHttpRequestExceptionHandler(problemDetailsHelper),
                new CouldNotParseRequestExceptionHandler(problemDetailsHelper),
                new UnexpectedAggregateVersionExceptionHandler(problemDetailsHelper),
                new ForbiddenExceptionHandler<NamensIsNietGemachtigdVoorVereniging>(problemDetailsHelper),
                new ForbiddenExceptionHandler<NamensIsNietDeOntvanger>(problemDetailsHelper),
                new ForbiddenExceptionHandler<NamensIsNietDeAanvrager>(problemDetailsHelper),
                new ForbiddenExceptionHandler<AanvragerIsGeenPartijBijRelatieaanvraag>(problemDetailsHelper),
                new JsonReaderExceptionHandler(problemDetailsHelper),
            },
            problemDetailsHelper: problemDetailsHelper
        );

        app.UseExceptionHandler404Allowed(b =>
        {
            b.UseCors(StartupConstants.AllowSpecificOrigin);

            b.UseMiddleware<ProblemDetailsMiddleware>();

            ConfigureMiddleware(b);

            var requestLocalizationOptions = app
                .Services.GetRequiredService<IOptions<RequestLocalizationOptions>>()
                .Value;

            b.UseRequestLocalization(requestLocalizationOptions);

            b.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = MediaTypeNames.Application.Json;

                var error = context.Features.Get<IExceptionHandlerFeature>();
                var exception = error?.Error;

                // Errors happening in the Apply() stuff result in an InvocationException due to the dynamic stuff.
                if (exception is TargetInvocationException && exception.InnerException != null)
                    exception = exception.InnerException;

                await exceptionHandler.HandleException(exception!, context: context);
            });
        });
    }

    private static void LoadConfiguration(WebApplicationBuilder builder, params string[] args)
    {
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
            .AddCommandLine(args)
            .AddInMemoryCollection();
    }

    private static void ConfigureMiddleware(IApplicationBuilder app)
    {
        app.UseMiddleware<EnableRequestRewindMiddleware>()
            .UseMiddleware<CorrelationIdMiddleware>()
            .UseMiddleware<AddHttpSecurityHeadersMiddleware>()
            .UseMiddleware<AddRemoteIpAddressMiddleware>(AddRemoteIpAddressMiddleware.UrnBasisregistersVlaanderenIp)
            .UseMiddleware<AddVersionHeaderMiddleware>(AddVersionHeaderMiddleware.HeaderName)
            .UseMiddleware<AddNoCacheHeadersMiddleware>()
            .UseMiddleware<DefaultResponseCompressionQualityMiddleware>(
                new Dictionary<string, double> { { "br", 1.0 }, { "gzip", 0.9 } }
            )
            .UseMiddleware<UnexpectedAggregateVersionMiddleware>()
            .UseMiddleware<InitiatorHeaderMiddleware>()
            .UseResponseCompression();
    }

    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        var elasticSearchOptionsSection = builder.Configuration.GetElasticSearchOptionsSection();
        var postgreSqlOptionsSection = builder.Configuration.GetPostgreSqlOptionsSection();
        var magdaOptionsSection = builder.Configuration.GetMagdaOptionsSection();
        var grarOptions = builder.Configuration.GetGrarOptions();
        var ipdcOptions = builder.Configuration.GetIpdcOptions();
        var wegwijsOptions = builder.Configuration.GetWegwijsOptions();
        var bewaartermijnOptions = builder.Configuration.GetBewaartermijnOptions();
        var relatieaanvraagOptions = builder.Configuration.GetRelatieaanvraagOptions();

        var appSettings = builder.Configuration.Get<AppSettings>();

        var sqsClient = grarOptions.Sqs.UseLocalStack
            ? new AmazonSQSClient(
                new BasicAWSCredentials(accessKey: "dummy", secretKey: "dummy"),
                new AmazonSQSConfig { ServiceURL = grarOptions.Wolverine.TransportServiceUrl, UseHttp = true }
            )
            : new AmazonSQSClient(RegionEndpoint.EUWest1);

        ConfigureClients(builder, appSettings, ipdcOptions, wegwijsOptions, grarOptions);

        builder.Services.AddMemoryCache();

        builder
            .Services.AddSingleton(postgreSqlOptionsSection)
            .AddSingleton(magdaOptionsSection)
            .AddSingleton(grarOptions)
            .AddSingleton(bewaartermijnOptions)
            .AddSingleton(appSettings)
            .AddSingleton(
                builder.Configuration.GetSection(nameof(OAuth2IntrospectionOptions)).Get<OAuth2IntrospectionOptions>()
            )
            .AddSingleton<IVCodeService, SequenceVCodeService>()
            .AddSingleton<IRelatieaanvraagIdService, SequenceRelatieaanvraagIdService>()
            .AddSingleton(relatieaanvraagOptions)
            .AddSingleton<IAmazonSQS>(sqsClient)
            .AddSingleton<IClock, Clock>()
            .AddSingleton<IGrarHttpClient>(sp => sp.GetRequiredService<GrarHttpClient>())
            .AddSingleton<IIpdcClient>(sp => sp.GetRequiredService<IpdcClient>())
            .AddSingleton<IWegwijsClient>(sp => sp.GetRequiredService<WegwijsClient>())
            .AddSingleton(grarOptions.GrarClient)
            .AddSingleton(new SlackWebhook(grarOptions.Kafka.SlackWebhook))
            .AddSingleton(elasticSearchOptionsSection)
            .AddScoped<ElasticSearchOptionsService>()
            .AddScoped<IMinimumScoreDuplicateDetectionConfig, ElasticSearchOptionsService>()
            .AddScoped<InitiatorProvider>()
            .AddScoped<IMagdaRegistreerInschrijvingCatchupService, MagdaRegistreerInschrijvingCatchupService>()
            .AddScoped<ICorrelationIdProvider, CorrelationIdProvider>()
            .AddScoped<InitiatorProvider>()
            .AddScoped<ICommandMetadataProvider, CommandMetadataProvider>()
            .AddScoped<IMagdaRegistreerInschrijvingService, MagdaRegistreerInschrijvingService>()
            .AddScoped<IMagdaCallReferenceService, MagdaCallReferenceService>()
            .AddScoped<IMagdaClient, MagdaClient>()
            .AddScoped<IMagdaGeefPersoonService, MagdaGeefPersoonService>()
            .AddScoped<IMagdaRegistreerInschrijvingValidator, MagdaRegistreerInschrijvingValidator>()
            .AddScoped<IMagdaGeefPersoonValidator, MagdaGeefPersoonValidator>()
            .AddScoped<ProbeerAdresTeMatchenCommandHandler>()
            .AddScoped<IVzerOrFvExistsQuery, VzerOrFvExistsQuery>()
            .AddScoped<IVerenigingenWithoutGeotagsQuery, VerenigingenWithoutGeotagsQuery>()
            .AddScoped<IVertegenwoordigerPersoonsgegevensRepository, VertegenwoordigerPersoonsgegevensRepository>()
            .AddScoped<IVertegenwoordigerPersoonsgegevensQuery, VertegenwoordigerPersoonsgegevensQuery>()
            .AddScoped<IBankrekeningnummerPersoonsgegevensRepository, BankrekeningnummerPersoonsgegevensRepository>()
            .AddScoped<IBankrekeningnummerPersoonsgegevensQuery, BankrekeningnummerPersoonsgegevensQuery>()
            .AddScoped<IRelatieaanvraagRepository, RelatieaanvraagRepository>()
            .AddScoped<IPersoonsgegevensProcessor, PersoonsgegevensProcessor>()
            .AddScoped<IOrganisatieBevoegdheidService, OrganisatieBevoegdheidService>()
            .AddScoped<PersoonsgegevensEventTransformers>()
            .AddTransient<IEventStore, EventStore>()
            .AddScoped<ISyncKszMessageHandler, SyncKszMessageHandler>()
            .AddTransient<IVerenigingStateQueryService, VerenigingStateQueryService>()
            .AddTransient<IStreamArchivalService, StreamArchivalService>()
            .AddTransient<INewAggregateSession, NewAggregateSession>()
            .AddTransient<IAggregateSession, AggregateSession>()
            .AddTransient<IDubbelDetectieRepository, DubbelDetectieRepository>()
            .AddTransient<IDuplicateVerenigingDetectionService, ZoekDuplicateVerenigingenQuery>()
            .AddTransient<IPostcodesInSameGemeenteService, PostcodesInSameGemeenteService>()
            .AddTransient<IGrarClient, GrarClient>()
            .AddTransient<IAdresMatchService, AdresMatchService>()
            .AddTransient<IAdresMatchStrategy, PerfectScoreMatchStrategy>()
            .AddTransient<IBevestigingsTokenHelper, BevestigingsTokenHelper>()
            .AddTransient<IRapporteerDubbeleVerenigingenService, RapporteerDubbeleVerenigingenService>()
            .AddTransient<IAddressVerrijkingsService, GrarAddressVerrijkingsService>()
            .AddTransient<IMagdaCallReferenceRepository, MagdaCallReferenceRepository>()
            .AddTransient<INotifier, SlackNotifier>()
            .AddTransient<ILocatieFinder, LocatieFinder>()
            .AddTransient<TeHeradresserenLocatiesMapper>()
            .AddTransient<ITeHeradresserenLocatiesProcessor, TeHeradresserenLocatiesProcessor>()
            .AddTransient<ITeOntkoppelenLocatiesProcessor, TeOntkoppelenLocatiesProcessor>()
            .AddTransient<IFusieEventProcessor, FusieEventProcessor>()
            .AddTransient<ITeHernummerenStraatEventProcessor, TeHernummerenStraatEventProcessor>()
            .AddTransient<IPostcodesFromGrarFetcher, PostcodesFromGrarFetcher>()
            .AddTransient<INutsLauFromGrarFetcher, NutsLauFromGrarFetcher>()
            .AddTransient<INutsAndLauSyncService, NutsAndLauSyncService>()
            .AddTransient<IWerkingsgebiedenService, WerkingsgebiedenService>()
            .AddTransient<IGeotagsService, GeotagsService>()
            .AddTransient<KboSyncHistoriekResponseMapper>()
            .AddTransient<VerenigingHistoriekResponseMapper>()
            .AddScoped<IMagdaGeefVerenigingService, MagdaGeefVerenigingService>()
            .AddScoped<IMagdaSyncGeefVerenigingService, SyncGeefVerenigingService>()
            .AddScoped<IFilterVzerOnlyQuery, FilterVzerOnlyQuery>()
            .AddScoped<VzerVertegenwoordigerForInszQuery>()
            .AddMarten(postgreSqlOptions: postgreSqlOptionsSection, builder.Environment.IsDevelopment())
            .AddElasticSearch(elasticSearchOptionsSection)
            .AddHttpContextAccessor()
            .AddControllers(options => options.Filters.Add<JsonRequestFilter>());

        builder.Services.TryAddEnumerable(
            ServiceDescriptor.Transient<IApiControllerSpecification, ApiControllerSpec>()
        );

        builder
            .Services.AddSingleton(
                new StartupConfigureOptions { Server = { BaseUrl = builder.Configuration.GetBaseUrl() } }
            )
            .ConfigureOptions<ProblemDetailsSetup>()
            .Configure<ProblemDetailsOptions>(cfg =>
            {
                foreach (var header in StartupConstants.ExposedHeaders)
                {
                    cfg.AllowedHeaderNames.Add(header);
                }
            })
            .TryAddEnumerable(
                ServiceDescriptor.Transient<IConfigureOptions<ProblemDetailsOptions>, ProblemDetailsOptionsSetup>()
            );

        builder
            .Services.AddMvcCore(cfg =>
            {
                cfg.RespectBrowserAcceptHeader = false;
                cfg.ReturnHttpNotAcceptable = true;

                cfg.Filters.Add(new LoggingFilterFactory(StartupConstants.HttpMethodsAsString));

                cfg.Filters.Add<OperationCancelledExceptionFilterAttribute>();

                cfg.EnableEndpointRouting = false;
            })
            .AddCors(cfg =>
            {
                cfg.AddPolicy(
                    name: StartupConstants.AllowAnyOrigin,
                    configurePolicy: corsPolicy =>
                        corsPolicy
                            .AllowAnyOrigin()
                            .WithMethods(StartupConstants.HttpMethodsAsString)
                            .WithHeaders(StartupConstants.Headers)
                            .WithExposedHeaders(StartupConstants.ExposedHeaders)
                            .SetPreflightMaxAge(TimeSpan.FromSeconds(60 * 15))
                );

                cfg.AddPolicy(
                    name: StartupConstants.AllowSpecificOrigin,
                    configurePolicy: corsPolicy =>
                        corsPolicy
                            .WithOrigins(builder.Configuration.GetValue<string[]>("Cors") ?? Array.Empty<string>())
                            .WithMethods(StartupConstants.HttpMethodsAsString)
                            .WithHeaders(StartupConstants.Headers)
                            .WithExposedHeaders(StartupConstants.ExposedHeaders)
                            .SetPreflightMaxAge(TimeSpan.FromSeconds(60 * 15))
                            .AllowCredentials()
                );
            })
            .AddControllersAsServices()
            .AddAuthorization(options =>
            {
                options.AddPolicy(
                    name: AdminGlobalPolicyName,
                    new AuthorizationPolicyBuilder()
                        .RequireClaim(claimType: ClaimConstants.ClaimTypes.Scope, ClaimConstants.Scopes.Admin)
                        .Build()
                );

                options.AddPolicy(
                    name: SuperAdminPolicyName,
                    new AuthorizationPolicyBuilder()
                        .RequireClaim(claimType: ClaimConstants.ClaimTypes.Scope, ClaimConstants.Scopes.Admin)
                        .RequireClaim(
                            claimType: ClaimConstants.ClaimTypes.ClientId,
                            allowedValues: appSettings.SuperAdminClientIds
                        )
                        .Build()
                );
            })
            .AddNewtonsoftJson(opt =>
            {
                opt.SerializerSettings.Converters.Add(
                    new StringEnumConverter(new DefaultNamingStrategy(), allowIntegerValues: false)
                );

                opt.SerializerSettings.Converters.Add(new NullOrEmptyDateOnlyJsonConvertor());
                opt.SerializerSettings.Converters.Add(new NullableNullOrEmptyDateOnlyJsonConvertor());
                opt.SerializerSettings.Converters.Add(new NullableDateOnlyJsonConvertor(WellknownFormats.DateOnly));
                opt.SerializerSettings.Converters.Add(new DateOnlyJsonConvertor(WellknownFormats.DateOnly));
                opt.SerializerSettings.NullValueHandling = NullValueHandling.Include;
                opt.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            })
            .AddXmlDataContractSerializerFormatters()
            .AddFormatterMappings()
            .AddApiExplorer();

        builder
            .Services.AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddOAuth2Introspection(
                authenticationScheme: JwtBearerDefaults.AuthenticationScheme,
                configureOptions: options =>
                {
                    var configOptions = builder
                        .Configuration.GetSection(nameof(OAuth2IntrospectionOptions))
                        .Get<OAuth2IntrospectionOptions>();

                    options.ClientId = configOptions.ClientId;
                    options.ClientSecret = configOptions.ClientSecret;
                    options.Authority = configOptions.Authority;
                    options.IntrospectionEndpoint = configOptions.IntrospectionEndpoint;
                }
            );

        builder
            .Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly())
            .AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddHealthChecks();

        builder.ConfigureOpenTelemetry([], new Instrumentation());

        // var connectionStrings = builder.Configuration
        //                                .GetSection("ConnectionStrings")
        //                                .GetChildren();

        // foreach (var connectionString in connectionStrings)
        // {
        //     healthChecksBuilder.AddSqlServer(
        //         connectionString.Value,
        //         name: $"sqlserver-{connectionString.Key.ToLowerInvariant()}",
        //         tags: new[] { StartupConstants.DatabaseTag, "sql", "sqlserver" });
        // }

        // health.AddDbContextCheck<LegacyContext>(
        //     $"dbcontext-{nameof(LegacyContext).ToLowerInvariant()}",
        //     tags: new[] { DatabaseTag, "sql", "sqlserver" });

        builder
            .Services.AddLocalization(cfg => cfg.ResourcesPath = "Resources")
            .AddSingleton<IStringLocalizerFactory, SharedStringLocalizerFactory<StartupDefaults.DefaultResources>>()
            .AddSingleton<ResourceManagerStringLocalizerFactory, ResourceManagerStringLocalizerFactory>()
            .Configure<RequestLocalizationOptions>(opts =>
            {
                opts.DefaultRequestCulture = new RequestCulture(new CultureInfo(StartupConstants.Culture));
                opts.SupportedCultures = new[] { new CultureInfo(StartupConstants.Culture) };
                opts.SupportedUICultures = new[] { new CultureInfo(StartupConstants.Culture) };

                opts.FallBackToParentCultures = true;
                opts.FallBackToParentUICultures = true;
            })
            .AddEndpointsApiExplorer()
            .AddResponseCompression(cfg =>
            {
                cfg.EnableForHttps = true;

                cfg.Providers.Add<BrotliCompressionProvider>();
                cfg.Providers.Add<GzipCompressionProvider>();

                cfg.MimeTypes = new[]
                {
                    // General
                    "text/plain",
                    "text/csv",
                    // Static files
                    "text/css",
                    "application/javascript",
                    // MVC
                    "text/html",
                    "application/xml",
                    "text/xml",
                    "application/json",
                    "text/json",
                    "application/ld+json",
                    "application/atom+xml",
                    // Fonts
                    "application/font-woff",
                    "font/otf",
                    "application/vnd.ms-fontobject",
                };
            })
            .Configure<GzipCompressionProviderOptions>(cfg => cfg.Level = CompressionLevel.Fastest)
            .Configure<BrotliCompressionProviderOptions>(cfg => cfg.Level = CompressionLevel.Fastest)
            .Configure<KestrelServerOptions>(serverOptions => serverOptions.AllowSynchronousIO = true);

        builder
            .Services.AddApiVersioning(cfg =>
            {
                cfg.ReportApiVersions = true;
            })
            .AddApiExplorer(cfg =>
            {
                cfg.GroupNameFormat = "'v'VVV";
                cfg.SubstituteApiVersionInUrl = true;
            });

        builder
            .Services.AddLocalization(cfg => cfg.ResourcesPath = "Resources")
            .AddSingleton<IStringLocalizerFactory, SharedStringLocalizerFactory<StartupDefaults.DefaultResources>>()
            .AddSingleton<ResourceManagerStringLocalizerFactory, ResourceManagerStringLocalizerFactory>()
            .Configure<RequestLocalizationOptions>(opts =>
            {
                const string fallbackCulture = "en-GB";
                var defaultRequestCulture = new RequestCulture(new CultureInfo(fallbackCulture));
                var supportedCulturesOrDefault = new[] { new CultureInfo(fallbackCulture) };

                opts.DefaultRequestCulture = defaultRequestCulture;
                opts.SupportedCultures = supportedCulturesOrDefault;
                opts.SupportedUICultures = supportedCulturesOrDefault;

                opts.FallBackToParentCultures = true;
                opts.FallBackToParentUICultures = true;
            })
            .Configure<RequestLocalizationOptions>(opts =>
            {
                const string fallbackCulture = "en-GB";
                var defaultRequestCulture = new RequestCulture(new CultureInfo(fallbackCulture));
                var supportedCulturesOrDefault = new[] { new CultureInfo(fallbackCulture) };

                opts.DefaultRequestCulture = defaultRequestCulture;
                opts.SupportedCultures = supportedCulturesOrDefault;
                opts.SupportedUICultures = supportedCulturesOrDefault;

                opts.FallBackToParentCultures = true;
                opts.FallBackToParentUICultures = true;
            });

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddAdminApiSwagger(appSettings);

        builder.Services.AddSingleton<ProblemDetailsHelper>().AddSingleton<IResponseWriter, ResponseWriter>();

        builder.Services.AddSingleton<IEventPreConflictResolutionStrategy, AddressMatchConflictResolutionStrategy>();
        builder.Services.AddSingleton<IEventPostConflictResolutionStrategy, AddressMatchConflictResolutionStrategy>();
        builder.Services.AddSingleton<EventConflictResolver>();

        builder.Services.AddSingleton<ISequenceGuarder<BeheerVerenigingDetailDocument>, BeheerDetailSequenceGuarder>();

        builder.Services.AddSingleton<
            ISequenceGuarder<BeheerVerenigingHistoriekDocument>,
            BeheerHistoriekSequenceGuarder
        >();

        builder.Services.AddSingleton<ISequenceGuarder<RelatieaanvraagDocument>, RelatieaanvraagSequenceGuarder>();

        builder.Services.AddSingleton<ISequenceGuarder<KoepelgegevensDocument>, KoepelrelatieSequenceGuarder>();

        builder.Services.AddSingleton(new KboSyncMetrics(new Meter(KboSyncMetrics.MeterName)));

        builder
            .Services.AddTransient<IBewaartermijnQuery, BewaartermijnQuery>()
            .AddTransient<IBeheerVerenigingDetailQuery, BeheerVerenigingDetailQuery>()
            .AddTransient<IBeheerVerenigingenZoekQuery, BeheerVerenigingenZoekQuery>()
            .AddTransient<INamensLeesmachtiging, NamensLeesmachtiging>()
            .AddTransient<NamensLeesmachtigingSequenceGuarder>()
            .AddTransient<IGetNamesForVCodesQuery, GetNamesForVCodesQuery>()
            .AddTransient<IKszSyncHistoriekQuery, KszSyncHistoriekQuery>();
    }

    private static void ConfigureClients(
        WebApplicationBuilder builder,
        AppSettings? appSettings,
        IpdcOptions ipdcOptions,
        WegwijsOptions wegwijsOptions,
        GrarOptions grarOptions
    )
    {
        builder
            .Services.AddHttpClient<AdminProjectionHostHttpClient>()
            .ConfigureHttpClient(httpClient =>
                httpClient.BaseAddress = new Uri(appSettings.BeheerProjectionHostBaseUrl)
            );

        builder
            .Services.AddHttpClient<PublicProjectionHostHttpClient>()
            .ConfigureHttpClient(httpClient =>
                httpClient.BaseAddress = new Uri(appSettings.PublicProjectionHostBaseUrl)
            );

        builder
            .Services.AddHttpClient<ScheduledHostHttpClient>()
            .ConfigureHttpClient(httpClient => httpClient.BaseAddress = new Uri(appSettings.ScheduledHostBaseUrl));

        builder
            .Services.AddHttpClient<IpdcClient>()
            .ConfigureHttpClient(httpClient =>
            {
                httpClient.BaseAddress = new Uri(ipdcOptions.HttpClient.BaseUrl);
                httpClient.DefaultRequestHeaders.Add(name: "x-api-key", value: ipdcOptions.HttpClient.ApiKey);
            });

        builder
            .Services.AddHttpClient<WegwijsClient>()
            .ConfigureHttpClient(httpClient =>
            {
                httpClient.BaseAddress = new Uri(wegwijsOptions.HttpClient.BaseUrl);
            });

        builder
            .Services.AddHttpClient<GrarHttpClient>()
            .ConfigureHttpClient(httpClient =>
            {
                httpClient.DefaultRequestHeaders.Add(name: "x-api-key", value: grarOptions.HttpClient.ApiKey);
                httpClient.BaseAddress = new Uri(grarOptions.HttpClient.BaseUrl);
            });
    }

    private static void ConfigureHostedServices(WebApplicationBuilder builder)
    {
        ConfigureAddresskafkaConsumer(builder);
        ConfigureRegistreerInschrijvingenVertegenwoordigers(builder);
    }

    private static void ConfigureRegistreerInschrijvingenVertegenwoordigers(WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton(new InitialiseerRegistreerInschrijvingOptions());

        builder.Services.AddScoped<INietKboVerenigingenVCodesQuery, NietKboVerenigingenVCodesQuery>();

        builder.Services.AddHostedService(sp => new InitialRegistreerInschrijvingVertegenwoordigersService(
            sp.GetRequiredService<IServiceScopeFactory>(),
            sp.GetRequiredService<IDocumentStore>(),
            sp.GetRequiredService<InitialiseerRegistreerInschrijvingOptions>(),
            sp.GetRequiredService<ILogger<InitialRegistreerInschrijvingVertegenwoordigersService>>()
        ));
    }

    private static void ConfigureAddresskafkaConsumer(WebApplicationBuilder builder)
    {
        var grarOptions = builder.Configuration.GetGrarOptions();

        builder.Services.AddSingleton(new AddressKafkaConfiguration(grarOptions.Kafka));

        if (!grarOptions.Kafka.Enabled)
            return;

        builder.Services.AddHostedService<AddressKafkaConsumer>();
    }

    private static void ConfigureWebHost(WebApplicationBuilder builder) =>
        builder.WebHost.CaptureStartupErrors(captureStartupErrors: true);

    private static void ConfigureKestrel(WebApplicationBuilder builder)
    {
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.AddServerHeader = false;

            options.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(value: 120);

            options.Listen(
                new IPEndPoint(address: IPAddress.Any, port: 11004),
                configure: listenOptions =>
                {
                    listenOptions.UseConnectionLogging();
                    listenOptions.Protocols = HttpProtocols.Http1AndHttp2;
                }
            );

            options.ConfigureEndpointDefaults(c => c.Protocols = HttpProtocols.Http2);
        });
    }

    private static void ConfigureEncoding() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

    private static void ConfigureJsonSerializerSettings()
    {
        var jsonSerializerSettings = JsonSerializerSettingsProvider.CreateSerializerSettings().ConfigureDefaultForApi();
        jsonSerializerSettings.Converters.Add(new NullOrEmptyDateOnlyJsonConvertor());
        jsonSerializerSettings.Converters.Add(new NullableNullOrEmptyDateOnlyJsonConvertor());
        jsonSerializerSettings.Converters.Add(new NullableDateOnlyJsonConvertor(WellknownFormats.DateOnly));
        jsonSerializerSettings.Converters.Add(new DateOnlyJsonConvertor(WellknownFormats.DateOnly));
        jsonSerializerSettings.NullValueHandling = NullValueHandling.Include;
        jsonSerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();

        JsonConvert.DefaultSettings = () => jsonSerializerSettings;
    }

    private static void ConfigureAppDomainExceptions()
    {
        AppDomain.CurrentDomain.FirstChanceException += (_, eventArgs) =>
            Log.Debug(
                exception: eventArgs.Exception,
                messageTemplate: "FirstChanceException event raised in {AppDomain}",
                propertyValue: AppDomain.CurrentDomain.FriendlyName
            );

        AppDomain.CurrentDomain.UnhandledException += (_, eventArgs) =>
            Log.Fatal(
                (Exception)eventArgs.ExceptionObject,
                messageTemplate: "Encountered a fatal exception, exiting program"
            );
    }

    private static void ConfigureLifetimeHooks(WebApplication app)
    {
        app.Lifetime.ApplicationStarted.Register(() => Log.Information("Admin Api started"));

        app.Lifetime.ApplicationStopping.Register(() =>
        {
            Log.Information("Admin Api stopping");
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
