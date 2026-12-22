namespace AssociationRegistry.Admin.ProjectionHost.Infrastructure.Program.WebApplicationBuilder;

using System.Configuration;
using Constants;
using Elastic.Clients.Elasticsearch;
using Events;
using Hosts.Configuration.ConfigurationBindings;
using JasperFx;
using JasperFx.CodeGeneration;
using JasperFx.Events;
using JasperFx.Events.Daemon;
using JasperFx.Events.Projections;
using JasperFx.OpenTelemetry;
using Json;
using Marten;
using Marten.Newtonsoft;
using Marten.Services;
using MartenDb;
using MartenDb.BeheerZoeken;
using MartenDb.Logging;
using MartenDb.Setup;
using MartenDb.Subscriptions;
using MartenDb.Upcasters.Persoonsgegevens;
using Newtonsoft.Json;
using Projections.Bewaartermijnen;
using Projections.Detail;
using Projections.Erkenningen;
using Projections.EventHandling;
using Projections.EventHandling.Bewaartermijnen;
using Projections.EventHandling.Geotags;
using Projections.Historiek;
using Projections.Koepelrelaties;
using Projections.Lidmaatschappen;
using Projections.Locaties;
using Projections.PowerBiExport;
using Projections.Relatieaanvragen;
using Projections.Search;
using Projections.Search.DuplicateDetection;
using Projections.Search.Zoeken;
using Projections.Sync;
using Schema.Setup.Marten;
using Wolverine.Marten;
using ConfigurationManager = ConfigurationManager;

public static class ConfigureMartenExtensions
{
    public static IServiceCollection ConfigureProjectionsWithMarten(
        this IServiceCollection source,
        ConfigurationManager configurationManager,
        bool isDevelopment
    )
    {
        var martenConfiguration = AddMarten(source, configurationManager);

        if (configurationManager["ProjectionDaemonDisabled"]?.ToLowerInvariant() != "true")
            martenConfiguration.AddAsyncDaemon(isDevelopment ? DaemonMode.Solo : DaemonMode.HotCold);

        martenConfiguration.AssertDatabaseMatchesConfigurationOnStartup();

        source.CritterStackDefaults(options =>
        {
            options.Development.GeneratedCodeMode = TypeLoadMode.Dynamic;
            options.Development.ResourceAutoCreate = AutoCreate.None;

            options.Production.GeneratedCodeMode = TypeLoadMode.Static;
            options.Production.ResourceAutoCreate = AutoCreate.None;
            options.Production.SourceCodeWritingEnabled = false;
        });

        return source;
    }

    private static MartenServiceCollectionExtensions.MartenConfigurationExpression AddMarten(
        IServiceCollection services,
        ConfigurationManager configurationManager
    )
    {
        var martenConfigurationExpression = services
            .AddMarten(serviceProvider =>
            {
                var opts = new StoreOptions();

                return ConfigureStoreOptions(
                    opts,
                    serviceProvider,
                    serviceProvider.GetRequiredService<ILogger<LocatiesGekoppeldMetGrarProjection>>(),
                    serviceProvider.GetRequiredService<ILogger<LocatieZonderAdresMatchProjection>>(),
                    serviceProvider.GetRequiredService<ElasticsearchClient>(),
                    serviceProvider.GetRequiredService<IHostEnvironment>().IsDevelopment(),
                    serviceProvider.GetRequiredService<ILogger<BeheerZoekenEventsConsumer>>(),
                    serviceProvider.GetRequiredService<ILogger<DuplicateDetectionEventsConsumer>>(),
                    () => serviceProvider.GetRequiredService<ILogger<MartenSubscription>>(),
                    serviceProvider.GetRequiredService<ILogger<SecureMartenLogger>>(),
                    configurationManager
                        .GetSection(PostgreSqlOptionsSection.SectionName)
                        .Get<PostgreSqlOptionsSection>(),
                    configurationManager
                        .GetSection(ElasticSearchOptionsSection.SectionName)
                        .Get<ElasticSearchOptionsSection>()
                );
            })
            .IntegrateWithWolverine(integration =>
            {
                integration.TransportSchemaName = WellknownSchemaNames.Wolverine;
                integration.MessageStorageSchemaName = WellknownSchemaNames.Wolverine;
            })
            .ProcessEventsWithWolverineHandlersInStrictOrder(
                BewaartermijnVertegenwoordigersEventHandler.ShardName.Name,
                o =>
                {
                    o.IncludeType<KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden>();
                    o.IncludeType<VertegenwoordigerWerdVerwijderd>();
                    o.IncludeType<VertegenwoordigerWerdVerwijderdUitKBO>();
                    o.IncludeType<VerenigingWerdVerwijderd>();
                    o.IncludeType<VerenigingWerdGestopt>();
                    o.IncludeType<VerenigingWerdGestoptInKBO>();
                    o.IncludeType<KBOStatusWerdGecorrigeerdNaarActief>();
                    o.Options.SubscribeFromSequence(0);
                }
            )
            .ProcessEventsWithWolverineHandlersInStrictOrder(
                HerberekenGeotagsEventHandler.ShardName.Name,
                o =>
                {
                    o.IncludeType<MaatschappelijkeZetelWerdOvergenomenUitKbo>();
                    o.IncludeType<MaatschappelijkeZetelWerdGewijzigdInKbo>();
                    o.Options.SubscribeFromSequence(0);
                }
            );

        return martenConfigurationExpression;
    }

    public static StoreOptions ConfigureStoreOptions(
        StoreOptions opts,
        IServiceProvider serviceProvider,
        ILogger<LocatiesGekoppeldMetGrarProjection> locatieLookupLogger,
        ILogger<LocatieZonderAdresMatchProjection> locatieZonderAdresMatchProjectionLogger,
        ElasticsearchClient elasticClient,
        bool isDevelopment,
        ILogger<BeheerZoekenEventsConsumer> beheerZoekenEventsConsumerLogger,
        ILogger<DuplicateDetectionEventsConsumer> duplicateDetectionEventsConsumerLogger,
        Func<ILogger<MartenSubscription>> subscriptionLogger,
        ILogger<SecureMartenLogger> secureMartenLogger,
        PostgreSqlOptionsSection? postgreSqlOptionsSection,
        ElasticSearchOptionsSection? elasticSearchOptionsSection
    )
    {
        return ConfigureStoreOptionsCore(
            opts,
            () => serviceProvider.GetRequiredService<IDocumentStore>().QuerySession(),
            locatieLookupLogger,
            locatieZonderAdresMatchProjectionLogger,
            elasticClient,
            isDevelopment,
            beheerZoekenEventsConsumerLogger,
            duplicateDetectionEventsConsumerLogger,
            subscriptionLogger,
            secureMartenLogger,
            postgreSqlOptionsSection,
            elasticSearchOptionsSection
        );
    }

    public static StoreOptions ConfigureStoreOptions(
        StoreOptions opts,
        ILogger<LocatiesGekoppeldMetGrarProjection> locatieLookupLogger,
        ILogger<LocatieZonderAdresMatchProjection> locatieZonderAdresMatchProjectionLogger,
        ElasticsearchClient elasticClient,
        bool isDevelopment,
        ILogger<BeheerZoekenEventsConsumer> beheerZoekenEventsConsumerLogger,
        ILogger<DuplicateDetectionEventsConsumer> duplicateDetectionEventsConsumerLogger,
        Func<ILogger<MartenSubscription>> subscriptionLogger,
        ILogger<SecureMartenLogger> secureMartenLogger,
        PostgreSqlOptionsSection? postgreSqlOptionsSection,
        ElasticSearchOptionsSection? elasticSearchOptionsSection
    )
    {
        IDocumentStore? builtStore = null;

        return ConfigureStoreOptionsCore(
            opts,
            () =>
            {
                builtStore ??= new DocumentStore(opts);
                return builtStore.QuerySession();
            },
            locatieLookupLogger,
            locatieZonderAdresMatchProjectionLogger,
            elasticClient,
            isDevelopment,
            beheerZoekenEventsConsumerLogger,
            duplicateDetectionEventsConsumerLogger,
            subscriptionLogger,
            secureMartenLogger,
            postgreSqlOptionsSection,
            elasticSearchOptionsSection
        );
    }

    private static StoreOptions ConfigureStoreOptionsCore(
        StoreOptions opts,
        Func<IQuerySession> querySessionFactory,
        ILogger<LocatiesGekoppeldMetGrarProjection> locatieLookupLogger,
        ILogger<LocatieZonderAdresMatchProjection> locatieZonderAdresMatchProjectionLogger,
        ElasticsearchClient elasticClient,
        bool isDevelopment,
        ILogger<BeheerZoekenEventsConsumer> beheerZoekenEventsConsumerLogger,
        ILogger<DuplicateDetectionEventsConsumer> duplicateDetectionEventsConsumerLogger,
        Func<ILogger<MartenSubscription>> subscriptionLogger,
        ILogger<SecureMartenLogger> secureMartenLogger,
        PostgreSqlOptionsSection? postgreSqlOptionsSection,
        ElasticSearchOptionsSection? elasticSearchOptionsSection
    )
    {
        static string GetPostgresConnectionString(PostgreSqlOptionsSection postgreSqlOptions) =>
            $"host={postgreSqlOptions.Host};"
            + $"database={postgreSqlOptions.Database};"
            + $"password={postgreSqlOptions.Password};"
            + $"username={postgreSqlOptions.Username}";

        var postgreSqlOptions =
            postgreSqlOptionsSection
            ?? throw new ConfigurationErrorsException("Missing a valid postgres configuration");

        var connectionString = GetPostgresConnectionString(postgreSqlOptions);

        opts.KeepV8Defaults();

        opts.UseNewtonsoftForSerialization(configure: settings =>
        {
            settings.DateParseHandling = DateParseHandling.None;
            settings.Converters.Add(new NullableDateOnlyJsonConvertor(WellknownFormats.DateOnly));
            settings.Converters.Add(new DateOnlyJsonConvertor(WellknownFormats.DateOnly));
        });

        if (!string.IsNullOrEmpty(postgreSqlOptions.Schema))
        {
            opts.Events.DatabaseSchemaName = postgreSqlOptions.Schema;
            opts.DatabaseSchemaName = postgreSqlOptions.Schema;
        }

        opts.Connection(connectionString);

        opts.OpenTelemetry.TrackConnections = TrackLevel.Normal;
        opts.OpenTelemetry.TrackEventCounters();
        opts.DisableNpgsqlLogging = !isDevelopment;

        if (!postgreSqlOptions.IncludeErrorDetail)
            opts.Logger(new SecureMartenLogger(secureMartenLogger));

        opts.Events.StreamIdentity = StreamIdentity.AsString;

        opts.Events.MetadataConfig.EnableAll();

        opts.Projections.StaleSequenceThreshold = TimeSpan.FromSeconds(3);

        opts.Projections.DaemonLockId = 1;

        opts.UpcastLegacyTombstoneEvents()
            .RegisterAllEventTypes()
            .RegisterProjectionDocumentTypes()
            .UpcastEvents(querySessionFactory);

        opts.Projections.Add(new BeheerVerenigingHistoriekProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new BeheerVerenigingDetailProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new BewaartermijnProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new PowerBiExportProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new PowerBiExportDubbelDetectieProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new BeheerKboSyncHistoriekProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new BeheerKszSyncHistoriekProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new LocatiesGekoppeldMetGrarProjection(locatieLookupLogger), ProjectionLifecycle.Async);
        opts.Projections.Add(
            new LocatieZonderAdresMatchProjection(locatieZonderAdresMatchProjectionLogger),
            ProjectionLifecycle.Async
        );
        opts.Projections.Add(new ErkenningProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new LidmaatschapProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new RelatieaanvraagProjection(), ProjectionLifecycle.Async);
        opts.Projections.Add(new KoepelrelatieProjection(), ProjectionLifecycle.Async);

        opts.Projections.Add(
            new MartenSubscription(
                new BeheerZoekenEventsConsumer(
                    elasticClient,
                    new BeheerZoekProjectionHandler(),
                    elasticSearchOptionsSection,
                    beheerZoekenEventsConsumerLogger
                ),
                BeheerZoekenHandledEvents.Types,
                subscriptionLogger()
            ),
            ProjectionLifecycle.Async,
            BeheerZoekProjectionHandler.ShardName.Name
        );
        opts.Projections.Add(
            new MartenSubscription(
                new DuplicateDetectionEventsConsumer(
                    elasticClient,
                    new DuplicateDetectionProjectionHandler(),
                    elasticSearchOptionsSection,
                    duplicateDetectionEventsConsumerLogger
                ),
                DuplicateDetectionHandledEvents.Types,
                subscriptionLogger()
            ),
            ProjectionLifecycle.Async,
            DuplicateDetectionProjectionHandler.ShardName.Name
        );

        return opts;
    }
}
