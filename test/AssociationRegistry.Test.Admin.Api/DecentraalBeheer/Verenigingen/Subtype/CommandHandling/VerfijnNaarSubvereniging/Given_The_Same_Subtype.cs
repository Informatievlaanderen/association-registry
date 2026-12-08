namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Subtype.CommandHandling.VerfijnNaarSubvereniging;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Subtypes.Subvereniging;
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
/// This will result in a te wijzigen subtype
/// </summary>
public class Given_The_Same_Subtype
{
    private readonly Fixture _fixture;
    private readonly VerenigingssubtypeWerdVerfijndNaarSubverenigingScenario _scenario;
    private readonly VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario _rechtspersoonScenario;
    private readonly VerfijnSubtypeNaarSubverenigingCommandHandler _commandHandler;
    private readonly MultipleVerenigingAggregateSessionMock _verenigingAggregateSessionMock;

    public Given_The_Same_Subtype()
    {
        _fixture = new Fixture().CustomizeDomain();
        _scenario = new VerenigingssubtypeWerdVerfijndNaarSubverenigingScenario();
        _rechtspersoonScenario = new VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario();
        _verenigingAggregateSessionMock = new MultipleVerenigingAggregateSessionMock(_scenario.GetVerenigingState());
        _verenigingAggregateSessionMock.WithVereniging(
            _rechtspersoonScenario
                .GetVerenigingState()
                .Apply(new VerenigingWerdGeidentificeerdAlsKoepel(_rechtspersoonScenario.VCode))
        );
        _commandHandler = new VerfijnSubtypeNaarSubverenigingCommandHandler(
            _verenigingAggregateSessionMock,
            new OpenRelatieaanvragenStub(),
            new ClockStub(new DateOnly(2025, 1, 1))
        );
    }

    private VCode HuidigeKoepel =>
        VCode.Create(_scenario.VerenigingssubtypeWerdVerfijndNaarSubvereniging.SubverenigingVan.AndereVereniging);

    [Fact]
    public async ValueTask With_Detail_Changes_Namens_Another_Vereniging_Then_Throw_NamensIsNietGemachtigdVoorVereniging()
    {
        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(null, null, SubverenigingBeschrijving.Create(_fixture.Create<string>())),
            HandelendeKoepel.Create(_rechtspersoonScenario.VCode, null)
        );

        var exception = await Assert.ThrowsAsync<NamensIsNietGemachtigdVoorVereniging>(() =>
            _commandHandler.Handle(
                new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
            )
        );

        exception.Message.Should().Be(ExceptionMessages.NamensIsNietGemachtigdVoorVereniging);
    }

    [Fact]
    public async ValueTask With_Relatie_Changes_Then_SubverenigingRelatieWerdGewijzigd()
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
            new SubverenigingRelatieWerdGewijzigd(
                _scenario.VCode,
                _rechtspersoonScenario.VCode,
                _rechtspersoonScenario.VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.Naam
            )
        );
    }

    [Fact]
    public async ValueTask With_Detail_Changes_Then_SubverenigingDetailsWerdenGewijzigd()
    {
        var subtypeIdentificatie = SubverenigingIdentificatie.Create(_fixture.Create<string>());
        var subtypeBeschrijving = SubverenigingBeschrijving.Create(_fixture.Create<string>());

        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(null, subtypeIdentificatie, subtypeBeschrijving),
            HandelendeKoepel.Create(HuidigeKoepel, null)
        );

        await _commandHandler.Handle(
            new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
        );

        _verenigingAggregateSessionMock.ShouldHaveSaved(
            _scenario.VCode,
            new SubverenigingDetailsWerdenGewijzigd(_scenario.VCode, subtypeIdentificatie, subtypeBeschrijving)
        );
    }

    [Fact]
    public async ValueTask With_No_Changes_Then_Nothing()
    {
        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(
                null,
                SubverenigingIdentificatie.Create(
                    _scenario.VerenigingssubtypeWerdVerfijndNaarSubvereniging.SubverenigingVan.Identificatie
                ),
                null
            ),
            HandelendeKoepel.Create(HuidigeKoepel, null)
        );

        await _commandHandler.Handle(
            new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
        );

        _verenigingAggregateSessionMock.ShouldNotHaveAnySaves(_scenario.VCode);
    }

    [Fact]
    public async ValueTask With_All_Null_Values_Then_Throw_WijzigSubverenigingMoetMinstensEenVeldTeWijzigenHebben()
    {
        var command = new VerfijnSubtypeNaarSubverenigingCommand(
            _scenario.VCode,
            new SubverenigingVanDto(null, null, null),
            HandelendeKoepel.Create(HuidigeKoepel, null)
        );

        var exception = await Assert.ThrowsAsync<WijzigSubverenigingMoetMinstensEenVeldTeWijzigenHebben>(() =>
            _commandHandler.Handle(
                new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(command, _fixture.Create<CommandMetadata>())
            )
        );
        exception.Message.Should().Be(ExceptionMessages.WijzigSubverenigingMoetMinstensEenVeldTeWijzigenHebben);
    }
}
