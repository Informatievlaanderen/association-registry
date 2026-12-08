namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Subtype.CommandHandling.VerfijnNaarSubvereniging;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Subtypes.Subvereniging;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.Framework;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingZonderEigenRechtspersoonlijkheid;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.Relatieaanvragen;
using AutoFixture;
using Common.Scenarios.CommandHandling.VerenigingMetRechtspersoonlijkheid;
using Common.StubsMocksFakes.VerenigingsRepositories;
using FluentAssertions;
using Resources;
using Xunit;

/// <summary>
/// This wil result in a verfijn naar subvereniging
/// </summary>
public class Given_A_Different_Subtype
{
    private readonly Fixture _fixture;
    private readonly VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdScenario _scenario;
    private readonly MultipleVerenigingAggregateSessionMock _verenigingAggregateSessionMock;
    private readonly VerfijnSubtypeNaarSubverenigingCommandHandler _commandHandler;
    private readonly VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario _rechtspersoonScenario;

    public Given_A_Different_Subtype()
    {
        _fixture = new Fixture().CustomizeDomain();
        _scenario = new VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdScenario();
        _verenigingAggregateSessionMock = new MultipleVerenigingAggregateSessionMock(_scenario.GetVerenigingState());
        _commandHandler = new VerfijnSubtypeNaarSubverenigingCommandHandler(
            _verenigingAggregateSessionMock,
            new OpenRelatieaanvragenStub(),
            new ClockStub(new DateOnly(2025, 1, 1))
        );
        _rechtspersoonScenario = new VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario();

        _verenigingAggregateSessionMock.WithVereniging(
            _rechtspersoonScenario
                .GetVerenigingState()
                .Apply(new VerenigingWerdGeidentificeerdAlsKoepel(_rechtspersoonScenario.VCode))
        );
    }

    public static TheoryData<IEvent[]> KoepelstatusEventsThatDoNotIdentifyAsKoepel =>
        new()
        {
            Array.Empty<IEvent>(),
            new IEvent[] { new KoepelstatusWerdTerugGezetNaarOnbekend("V0019002") },
            new IEvent[] { new VerenigingWerdGeidentificeerdAlsGeenKoepel("V0019002") },
        };

    [Theory]
    [MemberData(nameof(KoepelstatusEventsThatDoNotIdentifyAsKoepel))]
    public async ValueTask With_A_Koepel_That_Is_Not_Identified_As_Koepel_Then_It_Throws_BeoogdeKoepelIsNietAlsKoepelGeidentificeerd(
        IEvent[] koepelstatusEvents
    )
    {
        var koepelState = koepelstatusEvents.Aggregate(
            _rechtspersoonScenario.GetVerenigingState(),
            (state, @event) => state.Apply((dynamic)@event)
        );

        var aggregateSessionMock = new MultipleVerenigingAggregateSessionMock(_scenario.GetVerenigingState());
        aggregateSessionMock.WithVereniging(koepelState);

        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(_rechtspersoonScenario.VCode, null, null),
            HandelendeKoepel: null
        );

        var exception = await Assert.ThrowsAsync<BeoogdeKoepelIsNietAlsKoepelGeidentificeerd>(() =>
            new VerfijnSubtypeNaarSubverenigingCommandHandler(
                aggregateSessionMock,
                new OpenRelatieaanvragenStub(),
                new ClockStub(new DateOnly(2025, 1, 1))
            ).Handle(
                new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
            )
        );

        exception.Message.Should().Be(ExceptionMessages.BeoogdeKoepelIsNietAlsKoepelGeidentificeerd);
        aggregateSessionMock.SavedInvocations.Should().BeEmpty();
    }

    // The koepelstatus is never set automatically: only the vereniging is saved.
    [Fact]
    public async ValueTask Then_The_Koepel_Is_Not_Changed()
    {
        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(_rechtspersoonScenario.VCode, null, null),
            HandelendeKoepel: null
        );

        await _commandHandler.Handle(
            new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
        );

        _verenigingAggregateSessionMock
            .SavedInvocations.Keys.Select(vCode => vCode.Value)
            .Should()
            .BeEquivalentTo([_scenario.VCode.Value]);
    }

    [Fact]
    public async ValueTask Then_It_Saves_A_VerenigingssubtypeWerdVerfijndNaarSubvereniging()
    {
        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(_rechtspersoonScenario.VCode, null, null),
            HandelendeKoepel: null
        );

        await _commandHandler.Handle(
            new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
        );

        _verenigingAggregateSessionMock.ShouldHaveSaved(
            _scenario.VCode,
            new VerenigingssubtypeWerdVerfijndNaarSubvereniging(
                _scenario.VCode,
                new Registratiedata.SubverenigingVan(
                    _rechtspersoonScenario.VCode,
                    _rechtspersoonScenario.VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.Naam,
                    string.Empty,
                    string.Empty
                )
            )
        );
    }

    [Fact]
    public async ValueTask With_Invalid_VCode_Then_Throws_VCodeFormaatIsOngeldig()
    {
        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(null, null, null),
            HandelendeKoepel: null
        );

        await Assert.ThrowsAsync<VCodeFormaatIsOngeldig>(() =>
            _commandHandler.Handle(
                new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
            )
        );
    }
}
