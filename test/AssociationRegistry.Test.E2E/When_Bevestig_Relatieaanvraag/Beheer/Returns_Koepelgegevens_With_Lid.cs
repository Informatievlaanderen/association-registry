namespace AssociationRegistry.Test.E2E.When_Bevestig_Relatieaanvraag.Beheer;

using Admin.Api.WebApi.Verenigingen.Koepels.ResponseModels;
using Admin.Schema.Constants;
using DecentraalBeheer.Vereniging.Koepels;
using FluentAssertions;
using Framework.AlbaHost;
using Framework.ApiSetup;
using Framework.TestClasses;
using Xunit;

/// <summary>The confirmed lidmaatschap starts today: the vereniging is a lid of the koepel.</summary>
[Collection(nameof(BevestigRelatieaanvraagCollection))]
public class Returns_Koepelgegevens_With_Lid : End2EndTest<KoepelgegevensResponse>
{
    private readonly BevestigRelatieaanvraagContext _testContext;

    public Returns_Koepelgegevens_With_Lid(BevestigRelatieaanvraagContext testContext)
        : base(testContext.ApiSetup)
    {
        _testContext = testContext;
    }

    public override async Task<KoepelgegevensResponse> GetResponse(FullBlownApiSetup setup) =>
        await setup.AdminApiHost.GetKoepelgegevens(
            setup.AdminHttpClient,
            _testContext.Scenario.KoepelVCode,
            headers: new RequestParameters().WithExpectedSequence(_testContext.CommandResult.Sequence)
        );

    [Fact]
    public void With_The_Koepel() =>
        Response
            .Should()
            .BeEquivalentTo(
                new
                {
                    VCode = _testContext.Scenario.KoepelVCode,
                    Status = VerenigingStatus.Actief,
                    Koepelgegevens = new
                    {
                        Koepelstatus = Koepelstatus.Koepel.Value,
                        PrivacyVerklaringGeaccepteerd = false,
                    },
                },
                options => options.ExcludingMissingMembers()
            );

    [Fact]
    public void With_The_Vereniging_As_Lid() =>
        Response
            .Koepelgegevens.Leden.Should()
            .BeEquivalentTo([
                new KoepelrelatieResponse
                {
                    VCode = _testContext.Scenario.VerenigingVCode,
                    Naam = _testContext.Scenario.VerenigingWerdGeregistreerd.Naam,
                },
            ]);

    [Fact]
    public void Without_Subverenigingen() => Response.Koepelgegevens.Subverenigingen.Should().BeEmpty();
}
