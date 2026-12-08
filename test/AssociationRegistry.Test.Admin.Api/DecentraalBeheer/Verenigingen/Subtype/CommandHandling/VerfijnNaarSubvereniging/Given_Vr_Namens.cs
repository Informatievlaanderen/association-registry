namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Subtype.CommandHandling.VerfijnNaarSubvereniging;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Subtypes.Subvereniging;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingMetRechtspersoonlijkheid;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingZonderEigenRechtspersoonlijkheid;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.Relatieaanvragen;
using AssociationRegistry.Test.Common.StubsMocksFakes.VerenigingsRepositories;
using AutoFixture;
using FluentAssertions;
using Xunit;

/// <summary>
///     With vr-namens, a koepel can only make a vereniging its subvereniging when the vereniging was registered on its
///     behalf. A subvereniging that is already its own, it can always change. Without vr-namens a beheerder acts.
/// </summary>
public class Given_Vr_Namens
{
    private readonly Fixture _fixture = new Fixture().CustomizeDomain();
    private readonly VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdScenario _vzer = new();
    private readonly VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario _koepel = new();

    private VCode Vereniging => _vzer.VCode;
    private VCode Koepel => _koepel.VCode;
    private VCode AndereKoepel { get; }

    public Given_Vr_Namens()
    {
        AndereKoepel = _fixture.Create<VCode>();
    }

    [Fact]
    public async ValueTask Registered_On_Behalf_Of_The_Koepel_Then_It_Becomes_Its_Subvereniging()
    {
        var session = Session(Vzer(geregistreerdNamens: Koepel));

        await Handle(session, new SubverenigingVanDto(Koepel, null, null), namens: Koepel);

        session.ShouldHaveSaved(
            Vereniging,
            new VerenigingssubtypeWerdVerfijndNaarSubvereniging(
                Vereniging,
                new Registratiedata.SubverenigingVan(
                    Koepel,
                    _koepel.VerenigingMetRechtspersoonlijkheidWerdGeregistreerd.Naam,
                    string.Empty,
                    string.Empty
                )
            )
        );
    }

    [Fact]
    public async ValueTask Registered_On_Behalf_Of_The_Koepel_Then_It_May_Take_Over_A_Subvereniging_Of_Another_Koepel()
    {
        var session = Session(Vzer(geregistreerdNamens: Koepel, subverenigingVan: AndereKoepel));

        await Handle(session, new SubverenigingVanDto(Koepel, null, null), namens: Koepel);

        session.SavedInvocations.Keys.Should().BeEquivalentTo([Vereniging]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async ValueTask Not_Registered_On_Behalf_Of_The_Koepel_Then_It_Throws_NamensIsNietGemachtigdVoorVereniging(
        bool geregistreerdNamensEenAndereKoepel
    )
    {
        var session = Session(Vzer(geregistreerdNamens: geregistreerdNamensEenAndereKoepel ? AndereKoepel : null));

        var exception = await Assert.ThrowsAsync<NamensIsNietGemachtigdVoorVereniging>(() =>
            Handle(session, new SubverenigingVanDto(Koepel, null, null), namens: Koepel)
        );

        exception.Message.Should().Be(ExceptionMessages.NamensIsNietGemachtigdVoorVereniging);
        session.SavedInvocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask Already_Its_Subvereniging_Then_The_Koepel_May_Change_It_Without_Having_Registered_It()
    {
        var session = Session(Vzer(geregistreerdNamens: null, subverenigingVan: Koepel));

        await Handle(
            session,
            new SubverenigingVanDto(null, null, SubverenigingBeschrijving.Create(_fixture.Create<string>())),
            namens: Koepel
        );

        session.SavedInvocations.Keys.Should().BeEquivalentTo([Vereniging]);
    }

    [Fact]
    public async ValueTask Without_Vr_Namens_Then_A_Beheerder_May_Make_It_A_Subvereniging()
    {
        var session = Session(Vzer(geregistreerdNamens: null));

        await Handle(session, new SubverenigingVanDto(Koepel, null, null), namens: null);

        session.SavedInvocations.Keys.Should().BeEquivalentTo([Vereniging]);
    }

    private Task Handle(
        MultipleVerenigingAggregateSessionMock session,
        SubverenigingVanDto subverenigingVan,
        VCode? namens
    ) =>
        new VerfijnSubtypeNaarSubverenigingCommandHandler(
            session,
            new OpenRelatieaanvragenStub(),
            new ClockStub(new DateOnly(2025, 1, 1))
        ).Handle(
            new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(
                new VerfijnSubtypeNaarSubverenigingCommand(
                    Vereniging,
                    subverenigingVan,
                    namens is null ? null : HandelendeKoepel.Create(namens, subverenigingVan.AndereVereniging)
                ),
                _fixture.Create<CommandMetadata>() with
                {
                    Namens = namens,
                }
            )
        );

    private MultipleVerenigingAggregateSessionMock Session(VerenigingState vereniging)
    {
        var session = new MultipleVerenigingAggregateSessionMock(vereniging);
        session.WithVereniging(AlsKoepel(_koepel));

        return session;
    }

    private static VerenigingState AlsKoepel(VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario scenario) =>
        scenario.GetVerenigingState().Apply(new VerenigingWerdGeidentificeerdAlsKoepel(scenario.VCode));

    private VerenigingState Vzer(VCode? geregistreerdNamens, VCode? subverenigingVan = null)
    {
        var state = new VerenigingState().Apply(
            _vzer.VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd with
            {
                GeregistreerdNamens = geregistreerdNamens?.Value,
            }
        );

        return subverenigingVan is null
            ? state
            : state.Apply(
                new VerenigingssubtypeWerdVerfijndNaarSubvereniging(
                    Vereniging,
                    new Registratiedata.SubverenigingVan(subverenigingVan, string.Empty, string.Empty, string.Empty)
                )
            );
    }
}
