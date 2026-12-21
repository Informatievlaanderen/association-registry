namespace AssociationRegistry.Test.Projections.Beheer.Detail.VertegenwoordigerPersoonsgegevens;

using Admin.Schema.Detail;
using AssociationRegistry.Persoonsgegevens;
using Marten;
using Marten.Linq.SoftDeletes;
using Scenario.VertegenwoordigerPersoonsgegevens;

// VR-08: after the bewaartermijn the detail no longer holds the persoonsgegevens of the vertegenwoordiger.
[Collection(nameof(ProjectionContext))]
public class Given_BewaartermijnVerlopen_Na_Stopzetting(
    BeheerDetailScenarioFixture<BewaartermijnVerlopenNaStopzettingScenario> fixture
) : BeheerDetailScenarioClassFixture<BewaartermijnVerlopenNaStopzettingScenario>
{
    [Fact]
    public void Then_The_Persoonsgegevens_Are_Geanonimiseerd() =>
        BewaartermijnVerlopenAssertions.ShouldBeGeanonimiseerd(fixture.Result, fixture.Scenario);

    [Fact]
    public void Then_The_Other_Vertegenwoordigers_Are_Unchanged() =>
        BewaartermijnVerlopenAssertions.ShouldKeepTheOthers(fixture.Result, fixture.Scenario);
}

[Collection(nameof(ProjectionContext))]
public class Given_BewaartermijnVerlopen_Na_Verwijdering(
    BeheerDetailMaybeDeletedScenarioFixture<BewaartermijnVerlopenNaVerwijderingScenario> fixture
) : IClassFixture<BeheerDetailMaybeDeletedScenarioFixture<BewaartermijnVerlopenNaVerwijderingScenario>>
{
    [Fact]
    public void Then_The_Persoonsgegevens_Are_Geanonimiseerd() =>
        BewaartermijnVerlopenAssertions.ShouldBeGeanonimiseerd(fixture.Result, fixture.Scenario);

    [Fact]
    public void Then_The_Other_Vertegenwoordigers_Are_Unchanged() =>
        BewaartermijnVerlopenAssertions.ShouldKeepTheOthers(fixture.Result, fixture.Scenario);

    [Fact]
    public async ValueTask Then_The_Document_Stays_Deleted()
    {
        await using var session = fixture.Context.AdminStore.LightweightSession();

        var zichtbaar = await session
            .Query<BeheerVerenigingDetailDocument>()
            .SingleOrDefaultAsync(x => x.VCode == fixture.Scenario.AggregateId);

        zichtbaar.Should().BeNull();
    }
}

/// <summary>Also finds a soft-deleted document (a verwijderde vereniging).</summary>
public class BeheerDetailMaybeDeletedScenarioFixture<TScenario>(ProjectionContext context)
    : BeheerDetailScenarioFixture<TScenario>(context)
    where TScenario : IScenario, new()
{
    protected override async Task<BeheerVerenigingDetailDocument> GetResultAsync(
        IDocumentSession session,
        TScenario scenario
    ) =>
        await session
            .Query<BeheerVerenigingDetailDocument>()
            .Where(x => x.MaybeDeleted())
            .SingleAsync(x => x.VCode == scenario.AggregateId);
}

public static class BewaartermijnVerlopenAssertions
{
    public static void ShouldBeGeanonimiseerd(
        BeheerVerenigingDetailDocument document,
        BewaartermijnVerlopenScenarioBase scenario
    )
    {
        var vertegenwoordiger = document.Vertegenwoordigers.Single(v =>
            v.VertegenwoordigerId == scenario.GeanonimiseerdeVertegenwoordiger.VertegenwoordigerId
        );
        const string geanonimiseerd = WellKnownAnonymousFields.Geanonimiseerd;

        vertegenwoordiger
            .Should()
            .BeEquivalentTo(
                new
                {
                    scenario.GeanonimiseerdeVertegenwoordiger.VertegenwoordigerId,
                    scenario.GeanonimiseerdeVertegenwoordiger.IsPrimair,
                    Insz = geanonimiseerd,
                    Voornaam = geanonimiseerd,
                    Achternaam = geanonimiseerd,
                    Roepnaam = geanonimiseerd,
                    Rol = geanonimiseerd,
                    Email = geanonimiseerd,
                    Telefoon = geanonimiseerd,
                    Mobiel = geanonimiseerd,
                    SocialMedia = geanonimiseerd,
                    VertegenwoordigerContactgegevens = new
                    {
                        Email = geanonimiseerd,
                        Telefoon = geanonimiseerd,
                        Mobiel = geanonimiseerd,
                        SocialMedia = geanonimiseerd,
                    },
                }
            );
    }

    public static void ShouldKeepTheOthers(
        BeheerVerenigingDetailDocument document,
        BewaartermijnVerlopenScenarioBase scenario
    )
    {
        scenario.AndereVertegenwoordigers.Should().NotBeEmpty();

        foreach (var andere in scenario.AndereVertegenwoordigers)
            document
                .Vertegenwoordigers.Single(v => v.VertegenwoordigerId == andere.VertegenwoordigerId)
                .Should()
                .BeEquivalentTo(
                    new
                    {
                        andere.Insz,
                        andere.Voornaam,
                        andere.Achternaam,
                        andere.Email,
                    }
                );
    }
}
