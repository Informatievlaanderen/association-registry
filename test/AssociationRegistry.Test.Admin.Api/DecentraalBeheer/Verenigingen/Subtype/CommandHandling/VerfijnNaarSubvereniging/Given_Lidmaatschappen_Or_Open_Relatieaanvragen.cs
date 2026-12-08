namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Subtype.CommandHandling.VerfijnNaarSubvereniging;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Subtypes.Subvereniging;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.Relatieaanvragen;
using AssociationRegistry.Test.Common.StubsMocksFakes.VerenigingsRepositories;
using AutoFixture;
using FluentAssertions;
using Xunit;

/// <summary>
///     K6 and K7: to become subvereniging of a koepel, the vereniging has no lidmaatschap that has not ended, and no open
///     relatieaanvraag, with any koepel. As with a subverenigingsaanvraag.
/// </summary>
public class Given_Lidmaatschappen_Or_Open_Relatieaanvragen
{
    private static readonly DateOnly Vandaag = new(2025, 6, 1);
    private static readonly RelatieaanvraagId AanvraagId = RelatieaanvraagId.Create(7);

    [Fact]
    public async ValueTask With_A_Lidmaatschap_At_Another_Koepel_Then_It_Throws_VerenigingMetLidmaatschapKanGeenSubverenigingWorden()
    {
        var session = Session(Verenigingen.Vzer(Verenigingen.VerenigingC).MetLidmaatschap(Verenigingen.KoepelB));

        var exception = await Assert.ThrowsAsync<VerenigingMetLidmaatschapKanGeenSubverenigingWorden>(() =>
            Handle(session)
        );

        exception.Message.Should().Be(ExceptionMessages.VerenigingMetLidmaatschapKanGeenSubverenigingWorden);
        session.SavedInvocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask With_A_Future_Lidmaatschap_Then_It_Throws_VerenigingMetLidmaatschapKanGeenSubverenigingWorden()
    {
        var session = Session(
            Verenigingen.Vzer(Verenigingen.VerenigingC).MetLidmaatschap(Verenigingen.KoepelB, van: Vandaag.AddMonths(1))
        );

        await Assert.ThrowsAsync<VerenigingMetLidmaatschapKanGeenSubverenigingWorden>(() => Handle(session));

        session.SavedInvocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask With_An_Ended_Lidmaatschap_Then_It_Becomes_Subvereniging()
    {
        var session = Session(
            Verenigingen.Vzer(Verenigingen.VerenigingC).MetLidmaatschap(Verenigingen.KoepelB, tot: Vandaag.AddDays(-1))
        );

        await Handle(session);

        ShouldHaveBecomeSubvereniging(session);
    }

    [Fact]
    public async ValueTask With_An_Open_Lidmaatschapsaanvraag_Then_It_Throws_VerenigingMetOpenLidmaatschapsaanvraagKanGeenSubverenigingWorden()
    {
        var session = Session(Verenigingen.Vzer(Verenigingen.VerenigingC));
        var repository = new OpenRelatieaanvragenStub(
            OpenRelatieaanvragen.Geen with
            {
                Lidmaatschapsaanvragen = [new OpenRelatieaanvraag(AanvraagId, RelatieType.Lidmaatschap)],
            }
        );

        var exception = await Assert.ThrowsAsync<VerenigingMetOpenLidmaatschapsaanvraagKanGeenSubverenigingWorden>(() =>
            Handle(session, repository)
        );

        exception
            .Message.Should()
            .Be(
                string.Format(
                    ExceptionMessages.VerenigingMetOpenLidmaatschapsaanvraagKanGeenSubverenigingWorden,
                    AanvraagId.Value
                )
            );
        repository.Requested.Should().Equal((Verenigingen.KoepelA, Verenigingen.VerenigingC));
        session.SavedInvocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask With_An_Open_Subverenigingsaanvraag_Then_It_Throws_SubverenigingsaanvraagStaatAlOpen()
    {
        var session = Session(Verenigingen.Vzer(Verenigingen.VerenigingC));
        var repository = new OpenRelatieaanvragenStub(
            OpenRelatieaanvragen.Geen with
            {
                Subverenigingsaanvraag = new OpenRelatieaanvraag(AanvraagId, RelatieType.Subvereniging),
            }
        );

        var exception = await Assert.ThrowsAsync<SubverenigingsaanvraagStaatAlOpen>(() => Handle(session, repository));

        exception
            .Message.Should()
            .Be(string.Format(ExceptionMessages.SubverenigingsaanvraagStaatAlOpen, AanvraagId.Value));
        session.SavedInvocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask Already_Subvereniging_Of_The_Koepel_With_A_Lidmaatschap_Then_The_Relatie_Can_Still_Be_Changed()
    {
        var session = Session(
            Verenigingen
                .Vzer(Verenigingen.VerenigingC)
                .MetLidmaatschap(Verenigingen.KoepelB)
                .AlsSubverenigingVan(Verenigingen.KoepelA)
        );

        await Handle(session, identificatie: SubverenigingIdentificatie.Create("Rivendel"));

        session
            .SavedInvocations[Verenigingen.VerenigingC]
            .Should()
            .ContainSingle()
            .Which.Vereniging.UncommittedEvents.Should()
            .ContainSingle()
            .Which.Should()
            .BeOfType<SubverenigingDetailsWerdenGewijzigd>();
    }

    private static MultipleVerenigingAggregateSessionMock Session(VerenigingState vereniging)
    {
        var session = new MultipleVerenigingAggregateSessionMock(vereniging);
        session.WithVereniging(Verenigingen.Koepel(Verenigingen.KoepelA));

        return session;
    }

    private static async Task Handle(
        MultipleVerenigingAggregateSessionMock session,
        OpenRelatieaanvragenStub? repository = null,
        SubverenigingIdentificatie? identificatie = null
    )
    {
        var fixture = new Fixture().CustomizeDomain();

        await new VerfijnSubtypeNaarSubverenigingCommandHandler(
            session,
            repository ?? new OpenRelatieaanvragenStub(),
            new ClockStub(Vandaag)
        ).Handle(
            new CommandEnvelope<VerfijnSubtypeNaarSubverenigingCommand>(
                new VerfijnSubtypeNaarSubverenigingCommand(
                    Verenigingen.VerenigingC,
                    new SubverenigingVanDto(Verenigingen.KoepelA, identificatie, null),
                    HandelendeKoepel: null
                ),
                fixture.Create<CommandMetadata>()
            )
        );
    }

    private static void ShouldHaveBecomeSubvereniging(MultipleVerenigingAggregateSessionMock session) =>
        session
            .SavedInvocations[Verenigingen.VerenigingC]
            .Should()
            .ContainSingle()
            .Which.Vereniging.UncommittedEvents.Should()
            .ContainSingle()
            .Which.Should()
            .BeOfType<VerenigingssubtypeWerdVerfijndNaarSubvereniging>();
}
