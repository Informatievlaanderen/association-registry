namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling;
using Xunit;

public class Given_A_Reeds_Gewijzigd_Lidmaatschap
{
    [Fact]
    public async ValueTask Then_It_Saves_A_Lidmaatschap_With_Correct_LidmaatschapId()
    {
        var scenario = new LidmaatschapWerdGewijzigdScenario();
        var context = new VoegLidmaatschapToeContext(
            scenario.GetVerenigingState(),
            Verenigingen.Koepel(Verenigingen.KoepelA)
        );

        await context.Handle();

        context.ShouldHaveSaved(lidmaatschapId: 2);
    }
}
