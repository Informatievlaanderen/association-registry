namespace AssociationRegistry.Test.Projections.Beheer.Lidmaatschappen;

using Admin.Schema.Lidmaatschappen;
using Events;
using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdToegevoegd(LidmaatschapScenarioFixture<LidmaatschapWerdToegevoegdScenario> fixture)
    : LidmaatschapScenarioClassFixture<LidmaatschapWerdToegevoegdScenario>
{
    [Fact]
    public void Then_There_Is_A_Document_For_Each_Lidmaatschap() =>
        fixture
            .Result.Should()
            .BeEquivalentTo([
                Expected(fixture.Scenario.AggregateId, fixture.Scenario.LidmaatschapWerdToegevoegdFirst.Lidmaatschap),
                Expected(fixture.Scenario.AggregateId, fixture.Scenario.LidmaatschapWerdToegevoegdSecond.Lidmaatschap),
            ]);

    public static LidmaatschapDocument Expected(string vCode, Registratiedata.Lidmaatschap lidmaatschap) =>
        new()
        {
            Id = LidmaatschapDocument.CreateId(vCode, lidmaatschap.LidmaatschapId),
            VCode = vCode,
            LidmaatschapId = lidmaatschap.LidmaatschapId,
            Status = lidmaatschap.Status,
            Van = lidmaatschap.DatumVan,
            Tot = lidmaatschap.DatumTot,
        };
}
