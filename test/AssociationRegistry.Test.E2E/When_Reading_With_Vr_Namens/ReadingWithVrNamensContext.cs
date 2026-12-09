namespace AssociationRegistry.Test.E2E.When_Reading_With_Vr_Namens;

using Framework.ApiSetup;
using Framework.TestClasses;
using Scenarios.Givens.Koepels;
using Scenarios.Requests;
using Xunit;

[CollectionDefinition(nameof(ReadingWithVrNamensCollection))]
public class ReadingWithVrNamensCollection : ICollectionFixture<ReadingWithVrNamensContext> { }

/// <summary>Only given events: the tests read the koepel, its leden and a buitenstaander with vr-namens.</summary>
public class ReadingWithVrNamensContext : TestContextBase<KoepelMetLedenScenario, NullRequest>
{
    public ReadingWithVrNamensContext(FullBlownApiSetup apiSetup)
        : base(apiSetup)
    {
        CommandResult = CommandResult<NullRequest>.NullCommandResult();
    }

    protected override KoepelMetLedenScenario InitializeScenario() => new();

    protected override ValueTask ExecuteScenario(KoepelMetLedenScenario scenario) => ValueTask.CompletedTask;
}
