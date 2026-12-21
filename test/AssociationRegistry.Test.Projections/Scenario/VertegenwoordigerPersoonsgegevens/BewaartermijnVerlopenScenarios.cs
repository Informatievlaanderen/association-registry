namespace AssociationRegistry.Test.Projections.Scenario.VertegenwoordigerPersoonsgegevens;

using AssociationRegistry.Events;
using AutoFixture;

/// <summary>
///     The bewaartermijn of a vertegenwoordiger expires after the vereniging stopped or was deleted: the read models
///     hold the vertegenwoordiger until then (VR-08). Only the first vertegenwoordiger is anonymised.
/// </summary>
public abstract class BewaartermijnVerlopenScenarioBase : InszScenarioBase
{
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd VerenigingWerdGeregistreerd { get; }
    public IEvent EindeVereniging { get; }
    public VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd PersoonsgegevensWerdenGeanonimiseerd { get; }

    protected BewaartermijnVerlopenScenarioBase(Func<Fixture, string, IEvent> eindeVereniging)
    {
        VerenigingWerdGeregistreerd = AutoFixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>();
        EindeVereniging = eindeVereniging(AutoFixture, VerenigingWerdGeregistreerd.VCode);

        PersoonsgegevensWerdenGeanonimiseerd =
            AutoFixture.Create<VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd>() with
            {
                VCode = VerenigingWerdGeregistreerd.VCode,
                VertegenwoordigerId = GeanonimiseerdeVertegenwoordiger.VertegenwoordigerId,
            };
    }

    public Registratiedata.Vertegenwoordiger GeanonimiseerdeVertegenwoordiger =>
        VerenigingWerdGeregistreerd.Vertegenwoordigers[0];

    public Registratiedata.Vertegenwoordiger[] AndereVertegenwoordigers =>
        VerenigingWerdGeregistreerd.Vertegenwoordigers[1..];

    public override string AggregateId => VerenigingWerdGeregistreerd.VCode;
    public override string Insz => GeanonimiseerdeVertegenwoordiger.Insz;

    public override EventsPerVCode[] Events =>
        [new(AggregateId, VerenigingWerdGeregistreerd, EindeVereniging, PersoonsgegevensWerdenGeanonimiseerd)];
}

public class BewaartermijnVerlopenNaStopzettingScenario()
    : BewaartermijnVerlopenScenarioBase((fixture, _) => fixture.Create<VerenigingWerdGestopt>());

public class BewaartermijnVerlopenNaVerwijderingScenario()
    : BewaartermijnVerlopenScenarioBase(
        (fixture, vCode) => fixture.Create<VerenigingWerdVerwijderd>() with { VCode = vCode }
    );
