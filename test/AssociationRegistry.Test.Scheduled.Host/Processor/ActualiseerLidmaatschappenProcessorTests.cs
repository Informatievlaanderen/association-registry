namespace AssociationRegistry.Test.Scheduled.Host.Processor;

using Admin.Schema.Lidmaatschappen;
using AssociationRegistry.Framework;
using AssociationRegistry.Scheduled.Host.Lidmaatschappen.Actualiseer;
using AssociationRegistry.Scheduled.Host.Queries;
using CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.ActualiseerLidmaatschapStatus;
using Common.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Wolverine;

public class ActualiseerLidmaatschappenProcessorTests
{
    [Fact]
    public async Task Given_No_Te_Actualiseren_Lidmaatschappen_Then_Nothing_Is_Sent()
    {
        var messageBus = new Mock<IMessageBus>();

        await Processor([], messageBus).ActualiseerLidmaatschappen(CancellationToken.None);

        messageBus.Verify(
            x =>
                x.SendAsync(
                    It.IsAny<CommandEnvelope<ActualiseerLidmaatschapStatusCommand>>(),
                    It.IsAny<DeliveryOptions?>()
                ),
            Times.Never
        );
    }

    [Fact]
    public async Task Given_Te_Actualiseren_Lidmaatschappen_Then_A_Command_Is_Sent_For_Each()
    {
        var lidmaatschappen = new[] { ("V0001001", 1), ("V0001001", 3), ("V0001002", 1) };
        var messageBus = new Mock<IMessageBus>();

        await Processor(lidmaatschappen, messageBus).ActualiseerLidmaatschappen(CancellationToken.None);

        foreach (var (vCode, lidmaatschapId) in lidmaatschappen)
            messageBus.VerifyCommandSendAsync(
                new ActualiseerLidmaatschapStatusCommand(vCode, lidmaatschapId),
                Times.Once(),
                CommandMetadata.ForDigitaalVlaanderenProcess.Initiator
            );
    }

    private static ActualiseerLidmaatschappenProcessor Processor(
        (string VCode, int LidmaatschapId)[] lidmaatschappen,
        Mock<IMessageBus> messageBus
    )
    {
        var query = new Mock<ITeActualiserenLidmaatschappenQuery>();

        query
            .Setup(x => x.ExecuteAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                lidmaatschappen
                    .Select(lidmaatschap => new LidmaatschapDocument
                    {
                        Id = LidmaatschapDocument.CreateId(lidmaatschap.VCode, lidmaatschap.LidmaatschapId),
                        VCode = lidmaatschap.VCode,
                        LidmaatschapId = lidmaatschap.LidmaatschapId,
                    })
                    .ToArray()
            );

        return new ActualiseerLidmaatschappenProcessor(
            query.Object,
            messageBus.Object,
            NullLogger<ActualiseerLidmaatschappenProcessor>.Instance
        );
    }
}
