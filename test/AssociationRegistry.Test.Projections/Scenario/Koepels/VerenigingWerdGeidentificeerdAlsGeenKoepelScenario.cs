namespace AssociationRegistry.Test.Projections.Scenario.Koepels;

using AssociationRegistry.Events;
using AutoFixture;

/// <summary>
/// Een koepel wordt geïdentificeerd als niet-koepel.
/// </summary>
public class VerenigingWerdGeidentificeerdAlsGeenKoepelScenario : ScenarioBase
{
    public VerenigingMetRechtspersoonlijkheidWerdGeregistreerd VerenigingMetRechtspersoonlijkheidWerdGeregistreerd { get; }
    public VerenigingWerdGeidentificeerdAlsKoepel VerenigingWerdGeidentificeerdAlsKoepel { get; }
    public VerenigingWerdGeidentificeerdAlsGeenKoepel VerenigingWerdGeidentificeerdAlsGeenKoepel { get; }

    public VerenigingWerdGeidentificeerdAlsGeenKoepelScenario()
    {
        VerenigingMetRechtspersoonlijkheidWerdGeregistreerd =
            AutoFixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>();

        var vCode = VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.VCode;

        VerenigingWerdGeidentificeerdAlsKoepel = new VerenigingWerdGeidentificeerdAlsKoepel(vCode);
        VerenigingWerdGeidentificeerdAlsGeenKoepel = new VerenigingWerdGeidentificeerdAlsGeenKoepel(vCode);
    }

    public override string AggregateId => VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.VCode;

    public override EventsPerVCode[] Events =>
        [
            new(
                VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.VCode,
                VerenigingMetRechtspersoonlijkheidWerdGeregistreerd,
                VerenigingWerdGeidentificeerdAlsKoepel,
                VerenigingWerdGeidentificeerdAlsGeenKoepel
            ),
        ];
}
