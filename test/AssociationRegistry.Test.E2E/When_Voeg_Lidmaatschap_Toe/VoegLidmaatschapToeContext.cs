namespace AssociationRegistry.Test.E2E.When_Voeg_Lidmaatschap_Toe;

using Admin.Api.WebApi.Verenigingen.Lidmaatschap.VoegLidmaatschapToe.RequestModels;
using Framework.ApiSetup;
using Framework.TestClasses;
using Scenarios.Givens.FeitelijkeVereniging;
using Scenarios.Requests.FeitelijkeVereniging;
using Xunit;

public class VoegLidmaatschapToeContext
    : TestContextBase<VerenigingEnKoepelWerdenGeregistreerdScenario, VoegLidmaatschapToeRequest>
{
    protected override VerenigingEnKoepelWerdenGeregistreerdScenario InitializeScenario() => new();

    public VoegLidmaatschapToeContext(FullBlownApiSetup apiSetup)
        : base(apiSetup) { }

    protected override async ValueTask ExecuteScenario(VerenigingEnKoepelWerdenGeregistreerdScenario scenario)
    {
        CommandResult = await new VoegLidmaatschapToeRequestFactory(scenario).ExecuteRequest(ApiSetup);
    }
}

[CollectionDefinition(nameof(VoegLidmaatschapToeCollection))]
public class VoegLidmaatschapToeCollection : ICollectionFixture<VoegLidmaatschapToeContext> { }
