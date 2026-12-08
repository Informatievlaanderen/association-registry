namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.VoegLidmaatschapToe;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.Relatieaanvragen;
using AssociationRegistry.Test.Common.StubsMocksFakes.VerenigingsRepositories;
using AutoFixture;
using FluentAssertions;

/// <summary>A lidmaatschap of the vereniging with the koepel, added directly.</summary>
public class VoegLidmaatschapToeContext
{
    public static readonly DateOnly Vandaag = new(2025, 1, 1);

    private readonly Fixture _fixture = new Fixture().CustomizeDomain();
    private readonly MultipleVerenigingAggregateSessionMock _aggregateSession;
    private readonly VoegLidmaatschapToeCommandHandler _commandHandler;

    public VoegLidmaatschapToeContext(
        VerenigingState vereniging,
        VerenigingState koepel,
        OpenRelatieaanvragen? openRelatieaanvragen = null
    )
    {
        _aggregateSession = new MultipleVerenigingAggregateSessionMock(vereniging);
        _aggregateSession.WithVereniging(koepel);

        Repository = new OpenRelatieaanvragenStub(openRelatieaanvragen);

        _commandHandler = new VoegLidmaatschapToeCommandHandler(_aggregateSession, Repository, new ClockStub(Vandaag));

        Command = new VoegLidmaatschapToeCommand(
            vereniging.VCode,
            _fixture.Create<ToeTeVoegenLidmaatschap>() with
            {
                AndereVereniging = koepel.VCode,
            }
        );
    }

    public VoegLidmaatschapToeCommand Command { get; }
    public OpenRelatieaanvragenStub Repository { get; }

    public async Task<EntityCommandResult> Handle() =>
        await _commandHandler.Handle(
            new CommandEnvelope<VoegLidmaatschapToeCommand>(Command, _fixture.Create<CommandMetadata>())
        );

    public void ShouldHaveSaved(int lidmaatschapId) =>
        _aggregateSession.ShouldHaveSaved(
            Command.VCode,
            new LidmaatschapWerdToegevoegd(
                Command.VCode,
                new Registratiedata.Lidmaatschap(
                    lidmaatschapId,
                    Command.Lidmaatschap.AndereVereniging,
                    Command.Lidmaatschap.AndereVerenigingNaam,
                    Command.Lidmaatschap.Geldigheidsperiode.Van.DateOnly,
                    Command.Lidmaatschap.Geldigheidsperiode.Tot.DateOnly,
                    Command.Lidmaatschap.Identificatie,
                    Command.Lidmaatschap.Beschrijving,
                    LidmaatschapStatus.Bepaal(Command.Lidmaatschap.Geldigheidsperiode, Vandaag).Value
                )
            )
        );

    public void ShouldNotHaveSaved() => _aggregateSession.SavedInvocations.Should().BeEmpty();
}
