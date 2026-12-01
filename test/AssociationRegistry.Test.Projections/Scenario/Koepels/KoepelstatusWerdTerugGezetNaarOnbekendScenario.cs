namespace AssociationRegistry.Test.Projections.Scenario.Koepels;

using AssociationRegistry.Events;
using AutoFixture;

public class KoepelstatusWerdTerugGezetNaarOnbekendScenario : ScenarioBase
{
    public VerenigingMetRechtspersoonlijkheidWerdGeregistreerd VerenigingMetRechtspersoonlijkheidWerdGeregistreerd { get; }
    public VerenigingWerdGeidentificeerdAlsKoepel VerenigingWerdGeidentificeerdAlsKoepel { get; }
    public KoepelstatusWerdTerugGezetNaarOnbekend KoepelstatusWerdTerugGezetNaarOnbekend { get; }

    public KoepelstatusWerdTerugGezetNaarOnbekendScenario()
    {
        VerenigingMetRechtspersoonlijkheidWerdGeregistreerd =
            AutoFixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>();

        var vCode = VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.VCode;

        VerenigingWerdGeidentificeerdAlsKoepel = new VerenigingWerdGeidentificeerdAlsKoepel(vCode);
        KoepelstatusWerdTerugGezetNaarOnbekend = new KoepelstatusWerdTerugGezetNaarOnbekend(vCode);
    }

    public override string AggregateId => VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.VCode;

    public override EventsPerVCode[] Events =>
        [
            new(
                VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.VCode,
                VerenigingMetRechtspersoonlijkheidWerdGeregistreerd,
                VerenigingWerdGeidentificeerdAlsKoepel,
                KoepelstatusWerdTerugGezetNaarOnbekend
            ),
        ];
}
