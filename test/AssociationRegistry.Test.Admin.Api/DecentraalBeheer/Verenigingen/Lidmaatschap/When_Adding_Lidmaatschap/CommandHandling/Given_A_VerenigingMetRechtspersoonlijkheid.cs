namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingMetRechtspersoonlijkheid;
using Xunit;

public class Given_A_VerenigingMetRechtspersoonlijkheid
{
    [Fact]
    public async ValueTask Then_It_Saves_A_Lidmaatschap()
    {
        var scenario = new VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario();
        var context = new VoegLidmaatschapToeContext(
            scenario.GetVerenigingState(),
            Verenigingen.Koepel(Verenigingen.KoepelA)
        );

        await context.Handle();

        context.ShouldHaveSaved(lidmaatschapId: 1);
    }
}
