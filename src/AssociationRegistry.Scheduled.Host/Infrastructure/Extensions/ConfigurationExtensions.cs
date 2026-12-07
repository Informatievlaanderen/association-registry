namespace AssociationRegistry.Scheduled.Host.Infrastructure.Extensions;

using Bewaartermijnen;
using DubbelBeheer;
using DubbelBeheer.Schema;
using Erkenningen;
using Erkenningen.Activeer;
using Erkenningen.Verloop;
using Framework;
using Hosts.Configuration.ConfigurationBindings;
using Lidmaatschappen.Actualiseer;
using Microsoft.Extensions.Configuration;
using PowerBi;
using Relatieaanvragen.Verval;

public static class ConfigurationExtensions
{
    public static PostgreSqlOptionsSection GetPostgreSqlOptions(this IConfiguration configuration)
    {
        var postgreSqlOptions = configuration
            .GetSection(PostgreSqlOptionsSection.SectionName)
            .Get<PostgreSqlOptionsSection>();

        ThrowIfInvalid();

        return postgreSqlOptions!;

        void ThrowIfInvalid()
        {
            if (postgreSqlOptions == null)
                throw new ArgumentNullException(nameof(postgreSqlOptions));

            const string sectionName = PostgreSqlOptionsSection.SectionName;

            Throw<ArgumentNullException>.IfNullOrWhiteSpace(
                postgreSqlOptions.Database,
                $"{sectionName}.{nameof(PostgreSqlOptionsSection.Database)}"
            );

            Throw<ArgumentNullException>.IfNullOrWhiteSpace(
                postgreSqlOptions.Host,
                $"{sectionName}.{nameof(PostgreSqlOptionsSection.Host)}"
            );

            Throw<ArgumentNullException>.IfNullOrWhiteSpace(
                postgreSqlOptions.Username,
                $"{sectionName}.{nameof(PostgreSqlOptionsSection.Username)}"
            );

            Throw<ArgumentNullException>.IfNullOrWhiteSpace(
                postgreSqlOptions.Password,
                $"{sectionName}.{nameof(PostgreSqlOptionsSection.Password)}"
            );
        }
    }

    public static BewaartermijnOptions GetBewaartermijnenOptions(this IConfiguration configuration)
    {
        var bewaartermijnOptions = configuration.GetSection(nameof(BewaartermijnOptions)).Get<BewaartermijnOptions>();

        if (bewaartermijnOptions == null)
            throw new ArgumentNullException(nameof(bewaartermijnOptions));

        bewaartermijnOptions.ThrowIfInValid();

        return bewaartermijnOptions;
    }

    public static PowerBiExportOptions GetPowerBiExportOptions(this IConfiguration configuration)
    {
        var powerBiExportOptions = configuration.GetSection(nameof(PowerBiExportOptions)).Get<PowerBiExportOptions>();

        powerBiExportOptions.ThrowIfInvalid();

        return powerBiExportOptions!;
    }

    public static ActiveerErkenningenOptions GetActiveerErkenningenOptions(this IConfiguration configuration)
    {
        var options = configuration.GetSection(nameof(ActiveerErkenningenOptions)).Get<ActiveerErkenningenOptions>();

        if (options is null)
            throw new ArgumentNullException(nameof(options));

        Throw<ArgumentNullException>.IfNullOrWhiteSpace(
            options.Cron,
            $"{nameof(ActiveerErkenningenOptions)}.{nameof(ActiveerErkenningenOptions.Cron)}"
        );

        return options;
    }

    public static VerloopErkenningenOptions GetVerloopErkenningenOptions(this IConfiguration configuration)
    {
        var options = configuration.GetSection(nameof(VerloopErkenningenOptions)).Get<VerloopErkenningenOptions>();

        if (options is null)
            throw new ArgumentNullException(nameof(options));

        Throw<ArgumentNullException>.IfNullOrWhiteSpace(
            options.Cron,
            $"{nameof(VerloopErkenningenOptions)}.{nameof(VerloopErkenningenOptions.Cron)}"
        );

        return options;
    }

    public static VervalRelatieaanvragenOptions GetVervalRelatieaanvragenOptions(this IConfiguration configuration)
    {
        var options = configuration
            .GetSection(nameof(VervalRelatieaanvragenOptions))
            .Get<VervalRelatieaanvragenOptions>();

        if (options is null)
            throw new ArgumentNullException(nameof(options));

        Throw<ArgumentNullException>.IfNullOrWhiteSpace(
            options.Cron,
            $"{nameof(VervalRelatieaanvragenOptions)}.{nameof(VervalRelatieaanvragenOptions.Cron)}"
        );

        return options;
    }

    public static ActualiseerLidmaatschappenOptions GetActualiseerLidmaatschappenOptions(
        this IConfiguration configuration
    )
    {
        var options = configuration
            .GetSection(nameof(ActualiseerLidmaatschappenOptions))
            .Get<ActualiseerLidmaatschappenOptions>();

        if (options is null)
            throw new ArgumentNullException(nameof(options));

        Throw<ArgumentNullException>.IfNullOrWhiteSpace(
            options.Cron,
            $"{nameof(ActualiseerLidmaatschappenOptions)}.{nameof(ActualiseerLidmaatschappenOptions.Cron)}"
        );

        return options;
    }

    public static DubbelImportOptions GetDubbelImportOptions(this IConfiguration configuration)
    {
        var options = configuration.GetSection(nameof(DubbelImportOptions)).Get<DubbelImportOptions>();

        if (options is null)
            throw new ArgumentNullException(nameof(options));

        Throw<ArgumentNullException>.IfNullOrWhiteSpace(
            options.SourceBucket,
            $"{nameof(DubbelImportOptions)}.{nameof(DubbelImportOptions.SourceBucket)}"
        );

        Throw<ArgumentNullException>.IfNullOrWhiteSpace(
            options.ReportBucket,
            $"{nameof(DubbelImportOptions)}.{nameof(DubbelImportOptions.ReportBucket)}"
        );

        return options;
    }

    private static void ThrowIfInvalid(this PowerBiExportOptions? powerBiExportOptions)
    {
        if (powerBiExportOptions == null)
            throw new ArgumentNullException(nameof(powerBiExportOptions));

        Throw<ArgumentNullException>.IfNullOrWhiteSpace(
            powerBiExportOptions.BucketName,
            $"{nameof(powerBiExportOptions)}.{nameof(PowerBiExportOptions.BucketName)}"
        );
    }

    private static void ThrowIfInValid(this BewaartermijnOptions opt)
    {
        Throw<ArgumentNullException>.IfNull(opt.SlackWebhook, nameof(opt.SlackWebhook));
    }
}
