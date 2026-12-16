namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.NamensMachtigingen;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Basisgegevens.VerenigingZonderEigenRechtspersoonlijkheid;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.VerenigingsRepositories;
using AutoFixture;
using FluentAssertions;
using Xunit;
using static Relatieaanvragen.Verenigingen;

/// <summary>
///     vr-namens may act on a vereniging when it is that vereniging, or its koepel: identified as koepel, with an accepted
///     privacyverklaring, not gestopt, and the vereniging is its subvereniging or has an actief lidmaatschap with it: status Actief
///     and the geldigheidsperiode runs today.
/// </summary>
public class Given_A_Command_With_Namens
{
    private static readonly DateOnly Vandaag = new(2026, 12, 1);
    private readonly Fixture _fixture = new Fixture().CustomizeDomain();

    private static VerenigingState KoepelMetPrivacyverklaring(VCode vCode) =>
        Koepel(vCode).Apply(new KoepelPrivacyverklaringWerdGeaccepteerd(vCode.Value));

    public static TheoryData<VerenigingState, VerenigingState> Gemachtigd =>
        new()
        {
            { KoepelMetPrivacyverklaring(KoepelA), Vzer(VerenigingC).AlsSubverenigingVan(KoepelA) },
            { KoepelMetPrivacyverklaring(KoepelA), Vzer(VerenigingC).MetLidmaatschap(KoepelA) },
            {
                KoepelMetPrivacyverklaring(KoepelA),
                Vzer(VerenigingC)
                    .MetLidmaatschap(KoepelA, van: Vandaag.AddYears(-1), tot: Vandaag, LidmaatschapStatus.Actief)
            },
        };

    public static TheoryData<VerenigingState, VerenigingState> NietGemachtigd =>
        new()
        {
            // no relation with the koepel
            { KoepelMetPrivacyverklaring(KoepelA), Vzer(VerenigingC) },
            // subvereniging or lid of another koepel
            { KoepelMetPrivacyverklaring(KoepelA), Vzer(VerenigingC).AlsSubverenigingVan(KoepelB) },
            { KoepelMetPrivacyverklaring(KoepelA), Vzer(VerenigingC).MetLidmaatschap(KoepelB) },
            // the lidmaatschap does not run today
            {
                KoepelMetPrivacyverklaring(KoepelA),
                Vzer(VerenigingC).MetLidmaatschap(KoepelA, van: Vandaag.AddYears(-2), tot: Vandaag.AddDays(-1))
            },
            {
                KoepelMetPrivacyverklaring(KoepelA),
                Vzer(VerenigingC).MetLidmaatschap(KoepelA, van: Vandaag.AddDays(1))
            },
            // the nightly job did not run yet: the status or the geldigheidsperiode does not allow it
            {
                KoepelMetPrivacyverklaring(KoepelA),
                Vzer(VerenigingC).MetLidmaatschap(KoepelA, tot: Vandaag.AddDays(-1), status: LidmaatschapStatus.Actief)
            },
            {
                KoepelMetPrivacyverklaring(KoepelA),
                Vzer(VerenigingC).MetLidmaatschap(KoepelA, van: Vandaag, status: LidmaatschapStatus.Gepland)
            },
            // the koepel did not accept the privacyverklaring, or is not identified as koepel
            { Koepel(KoepelA), Vzer(VerenigingC).AlsSubverenigingVan(KoepelA) },
            { KboVereniging(KoepelA), Vzer(VerenigingC).AlsSubverenigingVan(KoepelA) },
            { OnbekendOfHetEenKoepelIs(KoepelA), Vzer(VerenigingC).AlsSubverenigingVan(KoepelA) },
            { GeenKoepel(KoepelA), Vzer(VerenigingC).AlsSubverenigingVan(KoepelA) },
            // the koepel is gestopt
            {
                KoepelMetPrivacyverklaring(KoepelA) with
                {
                    VerenigingStatus = VerenigingStatus.Gestopt,
                },
                Vzer(VerenigingC).AlsSubverenigingVan(KoepelA)
            },
            {
                KoepelMetPrivacyverklaring(KoepelA) with
                {
                    VerenigingStatus = VerenigingStatus.Gestopt,
                },
                Vzer(VerenigingC).MetLidmaatschap(KoepelA)
            },
        };

    [Theory]
    [MemberData(nameof(Gemachtigd))]
    public async ValueTask With_The_Koepel_Of_The_Vereniging_Then_It_Is_Allowed(
        VerenigingState namens,
        VerenigingState vereniging
    )
    {
        var act = () => Before(new WijzigBasisgegevensCommand(vereniging.VCode), namens.VCode, namens, vereniging);

        await act.Should().NotThrowAsync();
    }

    [Theory]
    [MemberData(nameof(NietGemachtigd))]
    public async ValueTask With_Another_Vereniging_Then_It_Throws_NamensIsNietGemachtigdVoorVereniging(
        VerenigingState namens,
        VerenigingState vereniging
    )
    {
        var exception = await Assert.ThrowsAsync<NamensIsNietGemachtigdVoorVereniging>(() =>
            Before(new WijzigBasisgegevensCommand(vereniging.VCode), namens.VCode, namens, vereniging)
        );

        exception.Message.Should().Be(ExceptionMessages.NamensIsNietGemachtigdVoorVereniging);
    }

    [Fact]
    public async ValueTask With_The_Vereniging_Itself_Then_It_Is_Allowed()
    {
        var vereniging = Vzer(VerenigingC);

        var act = () => Before(new WijzigBasisgegevensCommand(VerenigingC), namens: VerenigingC, vereniging);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async ValueTask Without_Namens_Then_Nothing_Is_Checked()
    {
        var act = () => Before(new WijzigBasisgegevensCommand(VerenigingC), namens: null, Vzer(VerenigingC));

        await act.Should().NotThrowAsync();
    }

    private Task Before<TCommand>(TCommand command, VCode? namens, params VerenigingState[] verenigingen)
        where TCommand : class, ITargetsVereniging
    {
        var aggregateSession = new MultipleVerenigingAggregateSessionMock(verenigingen[0]);

        foreach (var vereniging in verenigingen.Skip(1))
            aggregateSession.WithVereniging(vereniging);

        var metadata = _fixture.Create<CommandMetadata>() with { Namens = namens };

        return NamensMachtigingMiddleware.BeforeAsync(
            new CommandEnvelope<TCommand>(command, metadata),
            aggregateSession,
            new ClockStub(Vandaag)
        );
    }
}
