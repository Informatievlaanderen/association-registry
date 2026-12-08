namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.Events;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingZonderEigenRechtspersoonlijkheid;
using FluentAssertions;
using Xunit;

public class Given_AndereVereniging_Is_Koepel_After_SubverenigingDetailsWerdenGewijzigd
{
    [Fact]
    public async ValueTask Then_It_Throws_VerenigingKanGeenLidWordenWaarvanZijAlReedsSubverenigingIs()
    {
        var scenario = new VerenigingssubtypeWerdVerfijndNaarSubverenigingScenario();

        var vereniging = scenario
            .GetVerenigingState()
            .Apply(new SubverenigingDetailsWerdenGewijzigd(scenario.VCode, "Gondor", "Minas Tirith"));

        var context = new VoegLidmaatschapToeContext(
            vereniging,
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
