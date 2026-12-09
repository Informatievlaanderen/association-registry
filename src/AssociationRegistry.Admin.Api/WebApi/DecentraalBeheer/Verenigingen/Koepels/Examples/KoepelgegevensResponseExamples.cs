namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Koepels.Examples;

using AssociationRegistry.Admin.Schema.Constants;
using DecentraalBeheer.Vereniging.Koepels;
using ResponseModels;
using Swashbuckle.AspNetCore.Filters;

public class KoepelgegevensResponseExamples : IExamplesProvider<KoepelgegevensResponse>
{
    public KoepelgegevensResponse GetExamples() =>
        new()
        {
            VCode = "V0001001",
            Status = VerenigingStatus.Actief,
            Koepelgegevens = new KoepelgegevensMetRelaties
            {
                Koepelstatus = Koepelstatus.Koepel.Value,
                PrivacyVerklaringGeaccepteerd = true,
                Leden =
                [
                    new KoepelrelatieResponse { VCode = "V0001002", Naam = "Sportclub Vooruit" },
                    new KoepelrelatieResponse { VCode = "V0001004", Naam = "Toneelvereniging Het Doek" },
                ],
                Subverenigingen = [new KoepelrelatieResponse { VCode = "V0001003", Naam = "Afdeling Noord" }],
            },
        };
}
