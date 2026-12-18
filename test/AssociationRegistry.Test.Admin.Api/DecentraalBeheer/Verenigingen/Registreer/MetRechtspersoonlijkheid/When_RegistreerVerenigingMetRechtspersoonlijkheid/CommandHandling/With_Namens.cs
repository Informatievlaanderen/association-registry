namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Registreer.MetRechtspersoonlijkheid.When_RegistreerVerenigingMetRechtspersoonlijkheid.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingUitKbo;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.EventStore;
using AssociationRegistry.Framework;
using AssociationRegistry.Magda.Kbo;
using AssociationRegistry.Test.Admin.Api.Framework.Fakes;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.Framework;
using AutoFixture;
using Common.Stubs.VCodeServices;
using Common.StubsMocksFakes.VerenigingsRepositories;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ResultNet;
using Xunit;
using static Relatieaanvragen.Verenigingen;

/// <summary>
///     With vr-namens the registration is saved with it as metadata: the historiek shows on whose behalf the vereniging
///     was registered.
/// </summary>
public class With_Namens
{
    [Fact]
    public async ValueTask Then_It_Saves_With_Namens_In_The_Metadata()
    {
        var fixture = new Fixture().CustomizeAdminApi();
        var command = fixture.Create<RegistreerVerenigingUitKboCommand>();
        var metadata = fixture.Create<CommandMetadata>() with { Namens = KoepelA };

        var aggregateSession = new Mock<INewAggregateSession>();
        aggregateSession
            .Setup(x =>
                x.SaveNew(
                    It.IsAny<VerenigingMetRechtspersoonlijkheid>(),
                    It.IsAny<CommandMetadata>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new StreamActionResult(Sequence: 1, Version: 1));

        var handler = new RegistreerVerenigingUitKboCommandHandler(
            aggregateSession.Object,
            new VerenigingsStateQueriesMock(),
            new InMemorySequentialVCodeService(),
            new MagdaGeefVerenigingNumberFoundServiceMock(
                new VerenigingVolgensKbo
                {
                    KboNummer = command.KboNummer,
                    Type = Verenigingstype.VZW,
                    Naam = fixture.Create<string>(),
                    KorteNaam = fixture.Create<string>(),
                    Startdatum = fixture.Create<DateOnly>(),
                    IsActief = true,
                }
            ),
            new MagdaRegistreerInschrijvingServiceMock(Result.Success()),
            NullLogger<RegistreerVerenigingUitKboCommandHandler>.Instance
        );

        await handler.Handle(new CommandEnvelope<RegistreerVerenigingUitKboCommand>(command, metadata));

        aggregateSession.Verify(
            x =>
                x.SaveNew(
                    It.IsAny<VerenigingMetRechtspersoonlijkheid>(),
                    It.Is<CommandMetadata>(m => m.Namens == KoepelA),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }
}
