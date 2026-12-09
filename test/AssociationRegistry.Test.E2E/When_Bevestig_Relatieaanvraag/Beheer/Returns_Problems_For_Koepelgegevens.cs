namespace AssociationRegistry.Test.E2E.When_Bevestig_Relatieaanvraag.Beheer;

using System.Net;
using Admin.Api;
using Alba;
using Framework.AlbaHost;
using Resources;
using Xunit;

[Collection(nameof(BevestigRelatieaanvraagCollection))]
public class Returns_Problems_For_Koepelgegevens
{
    private readonly BevestigRelatieaanvraagContext _testContext;

    public Returns_Problems_For_Koepelgegevens(BevestigRelatieaanvraagContext testContext)
    {
        _testContext = testContext;
    }

    /// <summary>The vereniging is lid, but not a koepel itself.</summary>
    [Fact]
    public async ValueTask For_A_Vereniging_That_Is_No_Koepel_Then_400()
    {
        await WaitForTheProjection();

        await _testContext.ApiSetup.AdminApiHost.Scenario(s =>
        {
            s.Get.Url($"/v1/verenigingen/{_testContext.Scenario.VerenigingVCode}/koepelgegevens");

            s.StatusCodeShouldBe(HttpStatusCode.BadRequest);
            s.ContentShouldContain(ExceptionMessages.VerenigingIsGeenKoepel);
        });
    }

    [Fact]
    public async ValueTask For_An_Unknown_Vereniging_Then_404()
    {
        await WaitForTheProjection();

        await _testContext.ApiSetup.AdminApiHost.Scenario(s =>
        {
            s.Get.Url("/v1/verenigingen/V9999999/koepelgegevens");

            s.StatusCodeShouldBe(HttpStatusCode.NotFound);
            s.ContentShouldContain(ValidationMessages.Status404Detail);
        });
    }

    // The koepel is in the projection once the confirmation is, and so is the vereniging.
    private async Task WaitForTheProjection() =>
        await _testContext.ApiSetup.AdminApiHost.GetKoepelgegevens(
            _testContext.ApiSetup.AdminHttpClient,
            _testContext.Scenario.KoepelVCode,
            headers: new RequestParameters().WithExpectedSequence(_testContext.CommandResult.Sequence)
        );
}
