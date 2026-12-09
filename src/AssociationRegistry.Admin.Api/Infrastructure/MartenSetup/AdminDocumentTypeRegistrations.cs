namespace AssociationRegistry.Admin.Api.Infrastructure.MartenSetup;

using DecentraalBeheer.Vereniging;
using Grar.NutsLau;
using HostedServices.GrarKafkaConsumer.Kafka;
using HostedServices.InitialRegistreerInschrijvingVertegenwoordigers;
using Hosts.Configuration.ConfigurationBindings;
using Integrations.Magda.Shared.Models;
using Marten;
using MartenDb.Relatieaanvragen;
using Schema.Bewaartermijn;
using Schema.Historiek;
using Schema.KboSync;
using Schema.Persoonsgegevens;
using Schema.PowerBiExport;
using Schema.Setup.Marten;
using BeheerVerenigingDetailDocument = Schema.Detail.BeheerVerenigingDetailDocument;
using LocatieLookupDocument = Schema.Locaties.LocatieLookupDocument;
using LocatieZonderAdresMatchDocument = Schema.Locaties.LocatieZonderAdresMatchDocument;

public static class AdminDocumentTypeRegistrations
{
    public static StoreOptions RegisterAdminDocumentTypes(this StoreOptions opts)
    {
        opts.RegisterDocumentType<AddressKafkaConsumerOffset>();
        opts.RegisterDocumentType<SettingOverride>();
        opts.Schema.For<MagdaCallReference>().Identity(x => x.Reference);

        opts.RegisterDocumentType<BeheerVerenigingDetailDocument>();
        opts.RegisterDocumentType<BeheerVerenigingHistoriekDocument>();

        opts.RegisterDocumentType<PowerBiExportDocument>();
        opts.Schema.For<PowerBiExportDocument>().UseNumericRevisions(true).UseOptimisticConcurrency(false);

        opts.RegisterDocumentType<LocatieLookupDocument>();
        opts.Schema.For<LocatieLookupDocument>().UseNumericRevisions(true).UseOptimisticConcurrency(false);

        opts.RegisterDocumentType<LocatieZonderAdresMatchDocument>();
        opts.Schema.For<LocatieZonderAdresMatchDocument>().UseNumericRevisions(true).UseOptimisticConcurrency(false);

        opts.RegisterDocumentType<BeheerKboSyncHistoriekGebeurtenisDocument>();

        opts.RegisterDocumentType<PostalNutsLauInfo>();
        opts.RegisterDocumentType<VertegenwoordigerPersoonsgegevensDocument>();
        opts.RegisterDocumentType<BankrekeningnummerPersoonsgegevensDocument>();
        opts.RegisterDocumentType<BewaartermijnDocument>();
        opts.Schema.For<BewaartermijnDocument>().UseNumericRevisions(true).UseOptimisticConcurrency(false);

        opts.RegisterDocumentType<InitialisatieInschrijvingenDocument>();

        opts.RegisterDocumentType<VerenigingState>();

        opts.RegisterRelatieaanvraagDocument();
        opts.RegisterOpenRelatieaanvraagDocument();
        opts.RegisterKoepelrelatieDocumenten();

        return opts;
    }
}
