namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Historiek.Examples;

using AssociationRegistry.Hosts.Configuration.ConfigurationBindings;
using ResponseModels;
using Swashbuckle.AspNetCore.Filters;

public class HistoriekResponseExamples : IExamplesProvider<HistoriekResponse>
{
    private readonly AppSettings _appSettings;

    public HistoriekResponseExamples(AppSettings appSettings)
    {
        _appSettings = appSettings;
    }

    public HistoriekResponse GetExamples() =>
        new()
        {
            Context = $"{_appSettings.PublicApiBaseUrl}/v1/contexten/beheer/historiek-vereniging-context.json",
            VCode = "V0000123",
            Gebeurtenissen = new HistoriekGebeurtenisResponse[]
            {
                new()
                {
                    Beschrijving = "Vereniging werd aangemaakt met naam 'Eerste vereniging'",
                    Gebeurtenis = "FeitelijkeVerenigingWerdGeregistreerd",
                    Data = new { Naam = "Eerste vereniging" },
                    Initiator = "OVO0001001",
                    Tijdstip = "2023-08-23 07:20",
                },
                new()
                {
                    Beschrijving = "Korte naam werd gewijzigd naar 'Eerste'.",
                    Gebeurtenis = "KorteNaamWerdGewijzigd",
                    Data = new { KorteNaam = "Eerste" },
                    Initiator = "OVO0001001",
                    Tijdstip = "2023-08-24 09:15",
                    Namens = "V0000456",
                },
            },
        };
}
