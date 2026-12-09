namespace AssociationRegistry.Test.E2E.When_Reading_With_Vr_Namens;

using System.Net;
using Admin.Api.Infrastructure;
using Alba;
using FluentAssertions;
using Framework.AlbaHost;
using Resources;
using Xunit;

/// <summary>
///     vr-namens may read a vereniging when it is that vereniging, or its koepel with an accepted privacyverklaring and
///     the vereniging is its actief lid or its subvereniging: the rules for writing.
/// </summary>
[Collection(nameof(ReadingWithVrNamensCollection))]
public class Returns_Detail_And_Historiek
{
    private readonly ReadingWithVrNamensContext _testContext;

    public Returns_Detail_And_Historiek(ReadingWithVrNamensContext testContext)
    {
        _testContext = testContext;
    }

    private string Koepel => _testContext.Scenario.Koepel.VCode;

    public static TheoryData<string> Endpoints => new() { "", "/historiek" };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_The_Koepel_Reading_Its_Actief_Lid_Then_200(string endpoint) =>
        await Get(_testContext.Scenario.Lid.VCode, endpoint, namens: Koepel, HttpStatusCode.OK);

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_The_Koepel_Reading_Its_Subvereniging_Then_200(string endpoint) =>
        await Get(_testContext.Scenario.Subvereniging.VCode, endpoint, namens: Koepel, HttpStatusCode.OK);

    /// <summary>The list of leden leaves them out, but the koepel still reads them.</summary>
    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_The_Koepel_Reading_Its_Gestopt_Lid_Then_200(string endpoint) =>
        await Get(_testContext.Scenario.GestoptLid.VCode, endpoint, namens: Koepel, HttpStatusCode.OK);

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_The_Koepel_Reading_Its_Dubbel_Lid_Then_200(string endpoint) =>
        await Get(_testContext.Scenario.DubbelLid.VCode, endpoint, namens: Koepel, HttpStatusCode.OK);

    /// <summary>Still Actief, but the tot-datum is past: the nightly job did not run yet.</summary>
    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_The_Koepel_Reading_A_Lid_Whose_Lidmaatschap_Ended_Then_403(string endpoint) =>
        await Get(_testContext.Scenario.VerlopenLidZonderJob.VCode, endpoint, namens: Koepel, HttpStatusCode.Forbidden);

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_A_Vereniging_Reading_Itself_Then_200(string endpoint) =>
        await Get(
            _testContext.Scenario.Buitenstaander.VCode,
            endpoint,
            namens: _testContext.Scenario.Buitenstaander.VCode,
            HttpStatusCode.OK
        );

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_The_Koepel_Reading_A_Gepland_Lid_Then_403(string endpoint) =>
        await Get(_testContext.Scenario.GeplandLid.VCode, endpoint, namens: Koepel, HttpStatusCode.Forbidden);

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_The_Koepel_Reading_A_Buitenstaander_Then_403(string endpoint) =>
        await Get(_testContext.Scenario.Buitenstaander.VCode, endpoint, namens: Koepel, HttpStatusCode.Forbidden);

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_A_Lid_Reading_Its_Koepel_Then_403(string endpoint) =>
        await Get(Koepel, endpoint, namens: _testContext.Scenario.Lid.VCode, HttpStatusCode.Forbidden);

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async ValueTask For_An_Unknown_Vereniging_Then_404_Before_403(string endpoint) =>
        await Get("V9999999", endpoint, namens: Koepel, HttpStatusCode.NotFound);

    private async Task Get(string vCode, string endpoint, string namens, HttpStatusCode expected)
    {
        var result = await _testContext.ApiSetup.AdminApiHost.Scenario(s =>
        {
            s.Get.Url($"/v1/verenigingen/{vCode}{endpoint}?expectedSequence={_testContext.MaxSequenceByScenario}");
            s.WithRequestHeader(WellknownHeaderNames.Namens, namens);

            s.StatusCodeShouldBe(expected);
        });

        if (expected == HttpStatusCode.Forbidden)
            (await result.ReadAsTextAsync()).Should().Contain(ExceptionMessages.NamensIsNietGemachtigdVoorVereniging);
    }
}
