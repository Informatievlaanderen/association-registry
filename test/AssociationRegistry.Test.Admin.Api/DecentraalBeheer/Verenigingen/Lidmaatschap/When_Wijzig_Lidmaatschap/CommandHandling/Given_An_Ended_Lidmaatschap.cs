namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Wijzig_Lidmaatschap.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.WijzigLidmaatschap;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging;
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
///     K6: a lidmaatschap that had ended and runs again is a new lidmaatschap, so the vereniging must be able to become
///     lid. Any other change is allowed.
/// </summary>
public class Given_An_Ended_Lidmaatschap
{
    private static readonly DateOnly Vandaag = new(2025, 6, 1);
    private static readonly DateOnly Einddatum = new(2025, 1, 31);
    private static readonly RelatieaanvraagId AanvraagId = RelatieaanvraagId.Create(7);

    private static readonly TeWijzigenLidmaatschap Heractiveer = new(
        new LidmaatschapId(1),
        GeldigVan: null,
        new GeldigTot(new DateOnly(2025, 12, 31)),
        Identificatie: null,
        Beschrijving: null
    );

    private static readonly TeWijzigenLidmaatschap WijzigBeschrijving = new(
        new LidmaatschapId(1),
        GeldigVan: null,
        GeldigTot: null,
        Identificatie: null,
        LidmaatschapBeschrijving.Create("Lid van de Witte Raad")
    );

    [Fact]
    public async ValueTask Reactivated_Then_It_Saves_The_Lidmaatschap()
    {
        var session = Session(
            Verenigingen.Vzer(Verenigingen.VerenigingC).MetLidmaatschap(Verenigingen.KoepelA, tot: Einddatum)
        );

        await Handle(session, Heractiveer);

        ShouldHaveSavedGewijzigd(session);
    }

    [Fact]
    public async ValueTask Reactivated_By_A_Subvereniging_Then_It_Throws_SubverenigingKanGeenLidWorden()
    {
        var session = Session(
            Verenigingen
                .Vzer(Verenigingen.VerenigingC)
                .MetLidmaatschap(Verenigingen.KoepelA, tot: Einddatum)
                .AlsSubverenigingVan(Verenigingen.KoepelB)
        );

        var exception = await Assert.ThrowsAsync<SubverenigingKanGeenLidWorden>(() => Handle(session, Heractiveer));

        exception.Message.Should().Be(ExceptionMessages.SubverenigingKanGeenLidWorden);
        session.SavedInvocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask Reactivated_With_An_Open_Subverenigingsaanvraag_Then_It_Throws_VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden()
    {
        var session = Session(
            Verenigingen.Vzer(Verenigingen.VerenigingC).MetLidmaatschap(Verenigingen.KoepelA, tot: Einddatum)
        );
        var repository = new OpenRelatieaanvragenStub(
            OpenRelatieaanvragen.Geen with
            {
                Subverenigingsaanvraag = new OpenRelatieaanvraag(AanvraagId, RelatieType.Subvereniging),
            }
        );

        var exception = await Assert.ThrowsAsync<VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden>(() =>
            Handle(session, Heractiveer, repository)
        );

        exception
            .Message.Should()
            .Be(
                string.Format(
                    ExceptionMessages.VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden,
                    AanvraagId.Value
                )
            );
        repository.Requested.Should().Equal((Verenigingen.KoepelA, Verenigingen.VerenigingC));
        session.SavedInvocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask Still_Ended_For_A_Subvereniging_Then_It_Saves_The_Lidmaatschap()
    {
        var session = Session(
            Verenigingen
                .Vzer(Verenigingen.VerenigingC)
                .MetLidmaatschap(Verenigingen.KoepelA, tot: Einddatum)
                .AlsSubverenigingVan(Verenigingen.KoepelB)
        );

        await Handle(session, WijzigBeschrijving);

        ShouldHaveSavedGewijzigd(session);
    }

    [Fact]
    public async ValueTask Not_Ended_For_A_Subvereniging_Then_It_Saves_The_Lidmaatschap()
    {
        var session = Session(
            Verenigingen
                .Vzer(Verenigingen.VerenigingC)
                .MetLidmaatschap(Verenigingen.KoepelA)
                .AlsSubverenigingVan(Verenigingen.KoepelB)
        );

        await Handle(session, Heractiveer);

        ShouldHaveSavedGewijzigd(session);
    }

    private static MultipleVerenigingAggregateSessionMock Session(VerenigingState vereniging) => new(vereniging);

    private static async Task Handle(
        MultipleVerenigingAggregateSessionMock session,
        TeWijzigenLidmaatschap lidmaatschap,
        OpenRelatieaanvragenStub? repository = null
    )
    {
        var fixture = new Fixture().CustomizeDomain();

        await new WijzigLidmaatschapCommandHandler(
            session,
            repository ?? new OpenRelatieaanvragenStub(),
            new ClockStub(Vandaag)
        ).Handle(
            new CommandEnvelope<WijzigLidmaatschapCommand>(
                new WijzigLidmaatschapCommand(Verenigingen.VerenigingC, lidmaatschap),
                fixture.Create<CommandMetadata>()
            )
        );
    }

    private static void ShouldHaveSavedGewijzigd(MultipleVerenigingAggregateSessionMock session) =>
        session
            .SavedInvocations[Verenigingen.VerenigingC]
            .Should()
            .ContainSingle()
            .Which.Vereniging.UncommittedEvents.Should()
            .ContainSingle()
            .Which.Should()
            .BeOfType<LidmaatschapWerdGewijzigd>();
}
