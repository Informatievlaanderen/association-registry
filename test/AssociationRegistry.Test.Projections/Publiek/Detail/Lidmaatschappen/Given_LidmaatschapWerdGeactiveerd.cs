namespace AssociationRegistry.Test.Projections.Publiek.Detail.Lidmaatschappen;

using Public.Schema.Detail;
using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdGeactiveerd(
    PubliekDetailScenarioFixture<LidmaatschapWerdGeactiveerdScenario> fixture
) : PubliekDetailScenarioClassFixture<LidmaatschapWerdGeactiveerdScenario>
{
    [Fact]
    public void Document_Is_Updated()
    {
        var lidmaatschap = fixture.Scenario.ExpectedLidmaatschap;

        fixture
            .Result.Lidmaatschappen.Single(x => x.LidmaatschapId == lidmaatschap.LidmaatschapId)
            .Should()
            .BeEquivalentTo(
                new PubliekVerenigingDetailDocument.Types.Lidmaatschap(
                    JsonLdMetadata: null,
                    lidmaatschap.LidmaatschapId,
                    lidmaatschap.AndereVereniging,
                    lidmaatschap.DatumVan,
                    lidmaatschap.DatumTot,
                    lidmaatschap.Identificatie,
                    lidmaatschap.Beschrijving,
                    lidmaatschap.Status
                ),
                config: options => options.Excluding(x => x.JsonLdMetadata)
            );
    }
}
