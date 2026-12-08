namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Wijzig_Lidmaatschap.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.WijzigLidmaatschap;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.Framework;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.Relatieaanvragen;
using AssociationRegistry.Vereniging;
using AutoFixture;
using Common.StubsMocksFakes.VerenigingsRepositories;
using Xunit;

public class Given_A_Lidmaatschap
{
    [Fact]
    public async ValueTask Then_It_Saves_A_Lidmaatschap()
    {
        var fixture = new Fixture().CustomizeDomain();

        var scenario = new LidmaatschapWerdToegevoegdScenario();

        var verenigingRepositoryMock = new AggregateSessionMock(scenario.GetVerenigingState());

        var commandHandler = new WijzigLidmaatschapCommandHandler(
            verenigingRepositoryMock,
            new OpenRelatieaanvragenStub(),
            new ClockStub(new DateOnly(2025, 1, 1))
        );

        var command = fixture.Create<WijzigLidmaatschapCommand>() with
        {
            VCode = scenario.VCode,
            Lidmaatschap = fixture.Create<TeWijzigenLidmaatschap>() with
            {
                LidmaatschapId = new LidmaatschapId(scenario.LidmaatschapWerdToegevoegd.Lidmaatschap.LidmaatschapId),
            },
        };

        await commandHandler.Handle(
            new CommandEnvelope<WijzigLidmaatschapCommand>(command, fixture.Create<CommandMetadata>())
        );

        verenigingRepositoryMock.ShouldHaveSavedExact(
            new LidmaatschapWerdGewijzigd(
                scenario.VCode,
                new Registratiedata.Lidmaatschap(
                    command.Lidmaatschap.LidmaatschapId,
                    scenario.LidmaatschapWerdToegevoegd.Lidmaatschap.AndereVereniging,
                    scenario.LidmaatschapWerdToegevoegd.Lidmaatschap.AndereVerenigingNaam,
                    command.Lidmaatschap.GeldigVan,
                    command.Lidmaatschap.GeldigTot,
                    command.Lidmaatschap.Identificatie,
                    command.Lidmaatschap.Beschrijving,
                    LidmaatschapStatus
                        .Bepaal(
                            new Geldigheidsperiode(
                                new GeldigVan(command.Lidmaatschap.GeldigVan),
                                new GeldigTot(command.Lidmaatschap.GeldigTot)
                            ),
                            new DateOnly(2025, 1, 1)
                        )
                        .Value
                )
            )
        );
    }
}
