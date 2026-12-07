namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.VoegLidmaatschapToe;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.VerenigingsRepositories;
using AutoFixture;
using Common.AutoFixture;
using Common.Framework;
using Common.Scenarios.CommandHandling.VerenigingMetRechtspersoonlijkheid;
using Common.Scenarios.CommandHandling.VerenigingZonderEigenRechtspersoonlijkheid;
using Common.StubsMocksFakes.VerenigingsRepositories;
using Events;
using Xunit;

public class Given_SubverenigingWerdVerfijndNaarFeitelijkeVereniging
{
    [Fact]
    public async ValueTask Then_It_Saves_A_Lidmaatschap()
    {
        var fixture = new Fixture().CustomizeDomain();

        var rechtspersoonlijkheidScenario = new VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario();
        var subverenigingWerdVerfijndNaarFeitelijkeVerenigingScenario =
            new SubverenigingWerdVerfijndNaarFeitelijkeVerenigingScenario(rechtspersoonlijkheidScenario.VCode);

        var verenigingRepositoryMock = new MultipleVerenigingAggregateSessionMock(
            subverenigingWerdVerfijndNaarFeitelijkeVerenigingScenario.GetVerenigingState()
        );
        verenigingRepositoryMock.WithVereniging(rechtspersoonlijkheidScenario.GetVerenigingState());

        var verenigingsStateQueriesMock = new VerenigingsStateQueriesMock();
        var sut = new VoegLidmaatschapToeCommandHandler(
            verenigingRepositoryMock,
            verenigingsStateQueriesMock,
            new ClockStub(new DateOnly(2025, 1, 1))
        );

        var command = fixture.Create<VoegLidmaatschapToeCommand>() with
        {
            VCode = subverenigingWerdVerfijndNaarFeitelijkeVerenigingScenario.VCode,
            Lidmaatschap = fixture.Create<ToeTeVoegenLidmaatschap>() with
            {
                AndereVereniging = rechtspersoonlijkheidScenario.VCode,
            },
        };

        await sut.Handle(new CommandEnvelope<VoegLidmaatschapToeCommand>(command, fixture.Create<CommandMetadata>()));

        verenigingRepositoryMock.ShouldHaveSaved(
            subverenigingWerdVerfijndNaarFeitelijkeVerenigingScenario.VCode,
            new LidmaatschapWerdToegevoegd(
                subverenigingWerdVerfijndNaarFeitelijkeVerenigingScenario.VCode,
                new Registratiedata.Lidmaatschap(
                    1,
                    command.Lidmaatschap.AndereVereniging,
                    command.Lidmaatschap.AndereVerenigingNaam,
                    command.Lidmaatschap.Geldigheidsperiode.Van.DateOnly,
                    command.Lidmaatschap.Geldigheidsperiode.Tot.DateOnly,
                    command.Lidmaatschap.Identificatie,
                    command.Lidmaatschap.Beschrijving,
                    LidmaatschapStatus.Bepaal(command.Lidmaatschap.Geldigheidsperiode, new DateOnly(2025, 1, 1)).Value
                )
            )
        );
    }
}
