namespace AssociationRegistry.Test.Projections.Beheer.Detail.Lidmaatschappen;

using Admin.Schema.Detail;
using Scenario.Lidmaatschappen;

[Collection(nameof(ProjectionContext))]
public class Given_LidmaatschapWerdGeactiveerd(BeheerDetailScenarioFixture<LidmaatschapWerdGeactiveerdScenario> fixture)
    : BeheerDetailScenarioClassFixture<LidmaatschapWerdGeactiveerdScenario>
{
    [Fact]
    public void Metadata_Is_Updated() => fixture.Result.Metadata.Version.Should().Be(4);

    [Fact]
    public void Document_Is_Updated()
    {
        var lidmaatschap = fixture.Scenario.ExpectedLidmaatschap;

        fixture
            .Result.Lidmaatschappen.Single(x => x.LidmaatschapId == lidmaatschap.LidmaatschapId)
            .Should()
            .BeEquivalentTo(
                new Lidmaatschap(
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
