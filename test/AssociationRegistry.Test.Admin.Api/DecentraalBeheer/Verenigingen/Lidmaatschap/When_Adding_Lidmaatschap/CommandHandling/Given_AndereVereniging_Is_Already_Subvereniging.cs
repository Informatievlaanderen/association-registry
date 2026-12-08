namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingZonderEigenRechtspersoonlijkheid;
using FluentAssertions;
using Xunit;

public class Given_AndereVereniging_Is_Already_Subvereniging
{
    [Fact]
    public async ValueTask Then_It_Throws_VerenigingKanGeenLidWordenWaarvanZijAlReedsSubverenigingIs()
    {
        var scenario = new VerenigingssubtypeWerdVerfijndNaarSubverenigingScenario();
        var context = new VoegLidmaatschapToeContext(
            scenario.GetVerenigingState(),
            Verenigingen.Koepel(
                VCode.Create(scenario.VerenigingssubtypeWerdVerfijndNaarSubvereniging.SubverenigingVan.AndereVereniging)
            )
        );

        var exception = await Assert.ThrowsAsync<VerenigingKanGeenLidWordenWaarvanZijAlReedsSubverenigingIs>(() =>
            context.Handle()
        );

        exception.Message.Should().Be(ExceptionMessages.VerenigingKanGeenLidWordenWaarvanZijAlReedsSubverenigingIs);
        context.ShouldNotHaveSaved();
    }
}
