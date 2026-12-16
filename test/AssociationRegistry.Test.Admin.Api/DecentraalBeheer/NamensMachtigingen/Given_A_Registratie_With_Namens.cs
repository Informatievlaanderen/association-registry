namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.NamensMachtigingen;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingUitKbo;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingZonderEigenRechtspersoonlijkheid;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.Framework;
using AssociationRegistry.MartenDb.Store;
using AssociationRegistry.Test.Common.AutoFixture;
using AutoFixture;
using Be.Vlaanderen.Basisregisters.AggregateSource;
using FluentAssertions;
using Moq;
using Xunit;
using static Relatieaanvragen.Verenigingen;

/// <summary>
///     A registration keeps the vereniging from vr-namens, so that vereniging must exist and may not be verwijderd or
///     dubbel. Whether it is a koepel is checked later, when it acts on the registered vereniging.
/// </summary>
public class Given_A_Registratie_With_Namens
{
    private readonly Fixture _fixture = new Fixture().CustomizeAdminApi();

    [Fact]
    public async ValueTask With_An_Existing_Vereniging_Then_It_Is_Allowed()
    {
        var aggregateSession = new Mock<IAggregateSession>();
        aggregateSession
            .Setup(x => x.Load<VerenigingOfAnyKind>(KoepelA, It.IsAny<CommandMetadata>(), false, false))
            .ReturnsAsync(new VerenigingOfAnyKind());

        await Before(KoepelA, aggregateSession.Object);

        aggregateSession.Verify(
            x => x.Load<VerenigingOfAnyKind>(KoepelA, It.IsAny<CommandMetadata>(), false, false),
            Times.Once
        );
    }

    public static TheoryData<Exception> NietBruikbaar =>
        new(
            new Exception[]
            {
                new AggregateNotFoundException(KoepelA, typeof(VerenigingOfAnyKind)),
                new VerenigingIsVerwijderd(KoepelA),
                new VerenigingIsDubbel(KoepelA),
            }
        );

    [Theory]
    [MemberData(nameof(NietBruikbaar))]
    public async ValueTask With_An_Unknown_Verwijderde_Or_Dubbele_Vereniging_Then_It_Throws_NamensIsNietGemachtigdVoorVereniging(
        Exception bijLaden
    )
    {
        var aggregateSession = new Mock<IAggregateSession>();
        aggregateSession
            .Setup(x => x.Load<VerenigingOfAnyKind>(KoepelA, It.IsAny<CommandMetadata>(), false, false))
            .ThrowsAsync(bijLaden);

        await Assert.ThrowsAsync<NamensIsNietGemachtigdVoorVereniging>(() => Before(KoepelA, aggregateSession.Object));
    }

    [Fact]
    public async ValueTask Without_Namens_Then_Nothing_Is_Loaded()
    {
        var aggregateSession = new Mock<IAggregateSession>(MockBehavior.Strict);

        await Before(namens: null, aggregateSession.Object);
    }

    /// <summary>A registration from the KBO gets the same check: only the historiek keeps vr-namens.</summary>
    [Fact]
    public async ValueTask From_The_Kbo_With_An_Unknown_Vereniging_Then_It_Throws_NamensIsNietGemachtigdVoorVereniging()
    {
        var aggregateSession = new Mock<IAggregateSession>();
        aggregateSession
            .Setup(x => x.Load<VerenigingOfAnyKind>(KoepelA, It.IsAny<CommandMetadata>(), false, false))
            .ThrowsAsync(new AggregateNotFoundException(KoepelA, typeof(VerenigingOfAnyKind)));

        await Assert.ThrowsAsync<NamensIsNietGemachtigdVoorVereniging>(() =>
            GeregistreerdNamensMiddleware.BeforeAsync(
                new CommandEnvelope<RegistreerVerenigingUitKboCommand>(
                    _fixture.Create<RegistreerVerenigingUitKboCommand>(),
                    _fixture.Create<CommandMetadata>() with
                    {
                        Namens = KoepelA,
                    }
                ),
                aggregateSession.Object
            )
        );
    }

    private Task Before(VCode? namens, IAggregateSession aggregateSession) =>
        GeregistreerdNamensMiddleware.BeforeAsync(
            new CommandEnvelope<RegistreerVerenigingZonderEigenRechtspersoonlijkheidCommand>(
                _fixture.Create<RegistreerVerenigingZonderEigenRechtspersoonlijkheidCommand>(),
                _fixture.Create<CommandMetadata>() with
                {
                    Namens = namens,
                }
            ),
            aggregateSession
        );
}
