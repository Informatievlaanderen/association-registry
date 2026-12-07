namespace AssociationRegistry.Test.Projections.PowerBiExport;

using AutoFixture;
using DecentraalBeheer.Vereniging;
using Events;

public class LidmaatschapWerdVerlopenScenario : ScenarioBase
{
    public LidmaatschapWerdToegevoegd LidmaatschapWerdToegevoegd { get; }
    public LidmaatschapWerdVerlopen LidmaatschapWerdVerlopen { get; }
    public FeitelijkeVerenigingWerdGeregistreerd VerenigingenwerdenGeregistreerdDochter { get; }
    public FeitelijkeVerenigingWerdGeregistreerd VerenigingenwerdenGeregistreerdMoeder { get; }

    public LidmaatschapWerdVerlopenScenario()
    {
        VerenigingenwerdenGeregistreerdDochter = AutoFixture.Create<FeitelijkeVerenigingWerdGeregistreerd>();
        VerenigingenwerdenGeregistreerdMoeder = AutoFixture.Create<FeitelijkeVerenigingWerdGeregistreerd>();

        LidmaatschapWerdToegevoegd = AutoFixture.Create<LidmaatschapWerdToegevoegd>() with
        {
            VCode = VerenigingenwerdenGeregistreerdDochter.VCode,
            Lidmaatschap = AutoFixture.Create<Registratiedata.Lidmaatschap>() with
            {
                AndereVereniging = VerenigingenwerdenGeregistreerdMoeder.VCode,
                Status = LidmaatschapStatus.Actief.Value,
            },
        };

        LidmaatschapWerdVerlopen = new LidmaatschapWerdVerlopen(
            VerenigingenwerdenGeregistreerdDochter.VCode,
            LidmaatschapWerdToegevoegd.Lidmaatschap.LidmaatschapId
        );
    }

    public override string AggregateId => VerenigingenwerdenGeregistreerdDochter.VCode;

    public override EventsPerVCode[] Events =>
        [
            new(VerenigingenwerdenGeregistreerdMoeder.VCode, VerenigingenwerdenGeregistreerdMoeder),
            new(
                AggregateId,
                VerenigingenwerdenGeregistreerdDochter,
                LidmaatschapWerdToegevoegd,
                LidmaatschapWerdVerlopen
            ),
        ];
}
