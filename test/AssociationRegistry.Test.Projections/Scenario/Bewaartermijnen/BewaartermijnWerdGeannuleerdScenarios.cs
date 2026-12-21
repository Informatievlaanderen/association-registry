namespace AssociationRegistry.Test.Projections.Scenario.Bewaartermijnen;

using AutoFixture;
using Events;

public class BewaartermijnWerdGeannuleerdScenario : ScenarioBase
{
    public BewaartermijnWerdGestartV2 BewaartermijnWerdGestartV2 { get; }
    public BewaartermijnWerdGeannuleerd BewaartermijnWerdGeannuleerd { get; }

    public BewaartermijnWerdGeannuleerdScenario()
    {
        BewaartermijnWerdGestartV2 = AutoFixture.Create<BewaartermijnWerdGestartV2>();

        BewaartermijnWerdGeannuleerd = AutoFixture.Create<BewaartermijnWerdGeannuleerd>() with
        {
            BewaartermijnId = BewaartermijnWerdGestartV2.BewaartermijnId,
            VCode = BewaartermijnWerdGestartV2.VCode,
            PersoonsgegevensType = BewaartermijnWerdGestartV2.PersoonsgegevensType,
            EntityId = BewaartermijnWerdGestartV2.EntityId,
        };
    }

    public override string AggregateId => BewaartermijnWerdGestartV2.BewaartermijnId;

    public override EventsPerVCode[] Events =>
        [new(AggregateId, BewaartermijnWerdGestartV2, BewaartermijnWerdGeannuleerd)];
}

/// <summary>Geannuleerd, then started again by a new stopzetting, with another vervaldag and reden.</summary>
public class BewaartermijnWerdHerstartScenario : ScenarioBase
{
    private readonly BewaartermijnWerdGeannuleerdScenario _geannuleerd = new();

    public BewaartermijnWerdGestartV2 Herstart { get; }

    public BewaartermijnWerdHerstartScenario()
    {
        Herstart = _geannuleerd.BewaartermijnWerdGestartV2 with
        {
            Vervaldag = _geannuleerd.BewaartermijnWerdGestartV2.Vervaldag.PlusTicks(TimeSpan.FromDays(30).Ticks),
            Reden = AutoFixture.Create<string>(),
        };
    }

    public override string AggregateId => _geannuleerd.AggregateId;

    public override EventsPerVCode[] Events =>
        [
            new(
                AggregateId,
                _geannuleerd.BewaartermijnWerdGestartV2,
                _geannuleerd.BewaartermijnWerdGeannuleerd,
                Herstart
            ),
        ];
}
