namespace AssociationRegistry.Test.Projections.Scenario.Lidmaatschappen;

using DecentraalBeheer.Vereniging;
using Events;

/// <summary>The second lidmaatschap was actief, and the job lets it expire the day after its tot-datum.</summary>
public class LidmaatschapWerdVerlopenScenario : ScenarioBase
{
    private readonly LidmaatschapWerdToegevoegdScenario _werdToegevoegdScenario = new();
    public LidmaatschapWerdToegevoegd LidmaatschapWerdToegevoegd { get; }
    public LidmaatschapWerdVerlopen LidmaatschapWerdVerlopen { get; }

    /// <summary>The lidmaatschap as the projections should have it after the event.</summary>
    public Registratiedata.Lidmaatschap ExpectedLidmaatschap { get; }

    public LidmaatschapWerdVerlopenScenario()
    {
        LidmaatschapWerdToegevoegd = _werdToegevoegdScenario.LidmaatschapWerdToegevoegdSecond with
        {
            Lidmaatschap = _werdToegevoegdScenario.LidmaatschapWerdToegevoegdSecond.Lidmaatschap with
            {
                Status = LidmaatschapStatus.Actief.Value,
            },
        };

        _werdToegevoegdScenario.LidmaatschapWerdToegevoegdSecond = LidmaatschapWerdToegevoegd;

        LidmaatschapWerdVerlopen = new LidmaatschapWerdVerlopen(
            AggregateId,
            LidmaatschapWerdToegevoegd.Lidmaatschap.LidmaatschapId
        );
        ExpectedLidmaatschap = LidmaatschapWerdToegevoegd.Lidmaatschap with
        {
            Status = LidmaatschapStatus.Verlopen.Value,
        };
    }

    public override string AggregateId => _werdToegevoegdScenario.AggregateId;

    public override EventsPerVCode[] Events =>
        _werdToegevoegdScenario.Events.Union([new EventsPerVCode(AggregateId, LidmaatschapWerdVerlopen)]).ToArray();
}
