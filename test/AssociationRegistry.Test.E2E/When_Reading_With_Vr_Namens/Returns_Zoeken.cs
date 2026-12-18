namespace AssociationRegistry.Test.E2E.When_Reading_With_Vr_Namens;

using Admin.Api.Infrastructure;
using FluentAssertions;
using Framework.AlbaHost;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

/// <summary>Zoeken with vr-namens only finds what vr-namens may read.</summary>
[Collection(nameof(ReadingWithVrNamensCollection))]
public class Returns_Zoeken
{
    private readonly ReadingWithVrNamensContext _testContext;

    public Returns_Zoeken(ReadingWithVrNamensContext testContext)
    {
        _testContext = testContext;
    }

    /// <summary>
    ///     On the status of the lidmaatschap, not its datums: a lid whose lidmaatschap ended is found until the nightly
    ///     job sets it to Verlopen (its detail is not readable: 403). Gestopte leden are not found, a dubbele or
    ///     verwijderde vereniging never.
    /// </summary>
    [Fact]
    public async ValueTask For_The_Koepel_Then_Itself_And_Its_Actieve_Leden_And_Subverenigingen()
    {
        var scenario = _testContext.Scenario;

        (await Zoek(namens: scenario.Koepel.VCode))
            .Should()
            .BeEquivalentTo(
                scenario.Koepel.VCode,
                scenario.Lid.VCode,
                scenario.Subvereniging.VCode,
                scenario.VerlopenLidZonderJob.VCode
            );
    }

    [Fact]
    public async ValueTask For_A_Lid_Then_Only_Itself()
    {
        var lid = _testContext.Scenario.Lid.VCode;

        (await Zoek(namens: lid)).Should().BeEquivalentTo(lid);
    }

    private async Task<string[]> Zoek(string namens)
    {
        var host = _testContext.ApiSetup.AdminApiHost;

        var response = await host.GetBeheerZoeken(
            _testContext.ApiSetup.AdminHttpClient,
            "*",
            host.Services.GetRequiredService<IDocumentStore>(),
            headers: new RequestParameters()
                .With(WellknownHeaderNames.Namens, namens)
                .WithExpectedSequence(_testContext.MaxSequenceByScenario)
        );

        return response.Verenigingen.Select(x => x.VCode).ToArray();
    }
}
