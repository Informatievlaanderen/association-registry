namespace AssociationRegistry.Test.Projections.Scenario.Lidmaatschappen;

using DecentraalBeheer.Vereniging;
using Events;

/// <summary>The second lidmaatschap was gepland, and the job activates it on its van-datum.</summary>
public class LidmaatschapWerdGeactiveerdScenario : ScenarioBase
{
    private readonly LidmaatschapWerdToegevoegdScenario _werdToegevoegdScenario = new();
    public LidmaatschapWerdToegevoegd LidmaatschapWerdToegevoegd { get; }
    public LidmaatschapWerdGeactiveerd LidmaatschapWerdGeactiveerd { get; }

    /// <summary>The lidmaatschap as the projections should have it after the event.</summary>
    public Registratiedata.Lidmaatschap ExpectedLidmaatschap { get; }

    public LidmaatschapWerdGeactiveerdScenario()
    {
        LidmaatschapWerdToegevoegd = _werdToegevoegdScenario.LidmaatschapWerdToegevoegdSecond with
        {
            Lidmaatschap = _werdToegevoegdScenario.LidmaatschapWerdToegevoegdSecond.Lidmaatschap with
            {
                Status = LidmaatschapStatus.Gepland.Value,
            },
        };

        _werdToegevoegdScenario.LidmaatschapWerdToegevoegdSecond = LidmaatschapWerdToegevoegd;

        LidmaatschapWerdGeactiveerd = new LidmaatschapWerdGeactiveerd(
            AggregateId,
            LidmaatschapWerdToegevoegd.Lidmaatschap.LidmaatschapId
        );
        ExpectedLidmaatschap = LidmaatschapWerdToegevoegd.Lidmaatschap with
        {
            Status = LidmaatschapStatus.Actief.Value,
        };
    }

    public override string AggregateId => _werdToegevoegdScenario.AggregateId;

    public override EventsPerVCode[] Events =>
        _werdToegevoegdScenario.Events.Union([new EventsPerVCode(AggregateId, LidmaatschapWerdGeactiveerd)]).ToArray();
}
