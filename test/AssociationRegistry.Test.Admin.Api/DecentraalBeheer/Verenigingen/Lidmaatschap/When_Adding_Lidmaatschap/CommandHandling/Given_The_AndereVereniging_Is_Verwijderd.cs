namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.VoegLidmaatschapToe;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.Framework;
using AssociationRegistry.MartenDb.Store;
using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.Relatieaanvragen;
using AutoFixture;
using Moq;
using Xunit;

public class Given_The_AndereVereniging_Is_Verwijderd
{
    [Fact]
    public async ValueTask Then_It_Throws_VerenigingKanGeenLidWordenVanVerwijderdeVereniging()
    {
        var fixture = new Fixture().CustomizeDomain();
        var aggregateSession = new Mock<IAggregateSession>();

        var vereniging = Verenigingen.Vzer(Verenigingen.VerenigingC);

        aggregateSession
            .Setup(x =>
                x.Load<VerenigingOfAnyKind>(
                    vereniging.VCode,
                    It.IsAny<CommandMetadata>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>()
                )
            )
            .ReturnsAsync(() =>
            {
                var aggregate = new VerenigingOfAnyKind();
                aggregate.Hydrate(vereniging);

                return aggregate;
            });

        aggregateSession
            .Setup(x =>
                x.Load<VerenigingOfAnyKind>(
                    Verenigingen.KoepelA,
                    It.IsAny<CommandMetadata>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>()
                )
            )
            .ThrowsAsync(new VerenigingIsVerwijderd(Verenigingen.KoepelA));

        var commandHandler = new VoegLidmaatschapToeCommandHandler(
            aggregateSession.Object,
            new OpenRelatieaanvragenStub(),
            new ClockStub(new DateOnly(2025, 1, 1))
        );

        var command = new VoegLidmaatschapToeCommand(
            vereniging.VCode,
            fixture.Create<ToeTeVoegenLidmaatschap>() with
            {
                AndereVereniging = Verenigingen.KoepelA,
            }
        );

        await Assert.ThrowsAsync<VerenigingKanGeenLidWordenVanVerwijderdeVereniging>(async () =>
            await commandHandler.Handle(
                new CommandEnvelope<VoegLidmaatschapToeCommand>(command, fixture.Create<CommandMetadata>())
            )
        );

        aggregateSession.Verify(
            x => x.Save(It.IsAny<VerenigingsBase>(), It.IsAny<CommandMetadata>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }
}
