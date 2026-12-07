namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.VoegLidmaatschapToe;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.FeitelijkeVereniging;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AutoFixture;
using Common.StubsMocksFakes.VerenigingsRepositories;
using MartenDb.Store;
using Moq;
using Vereniging;
using Xunit;

public class Given_The_AndereVereniging_Is_Verwijderd
{
    [Fact]
    public async ValueTask Then_It_Saves_A_Lidmaatschap()
    {
        var fixture = new Fixture().CustomizeDomain();
        var aggregateSession = new Mock<IAggregateSession>();
        var verenigingStateQueryService = new Mock<IVerenigingStateQueryService>();

        var scenario = new FeitelijkeVerenigingWerdGeregistreerdScenario();

        var command = fixture.Create<VoegLidmaatschapToeCommand>() with { VCode = scenario.VCode };

        verenigingStateQueryService
            .Setup(x => x.IsVerwijderd(command.Lidmaatschap.AndereVereniging))
            .ReturnsAsync(true);

        var commandHandler = new VoegLidmaatschapToeCommandHandler(
            aggregateSession: aggregateSession.Object,
            queryService: verenigingStateQueryService.Object,
            clock: new ClockStub(new DateOnly(2025, 1, 1))
        );

        await Assert.ThrowsAsync<VerenigingKanGeenLidWordenVanVerwijderdeVereniging>(async () =>
            await commandHandler.Handle(
                new CommandEnvelope<VoegLidmaatschapToeCommand>(Command: command, fixture.Create<CommandMetadata>())
            )
        );
    }
}
