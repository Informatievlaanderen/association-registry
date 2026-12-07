namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Actualiseer_LidmaatschapStatus.CommandHandling;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.ActualiseerLidmaatschapStatus;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using AssociationRegistry.Test.Common.StubsMocksFakes.VerenigingsRepositories;
using AutoFixture;
using Xunit;

/// <summary>
///     The vereniging is lid of Gondor from 15 June 2025, and the lidmaatschap is still gepland. The job of the scheduled
///     host sends the command on that day, for a vereniging that may also be a dubbel.
/// </summary>
public class Given_A_Gepland_Lidmaatschap
{
    private static readonly DateOnly Van = new(2025, 6, 15);

    [Fact]
    public async ValueTask On_The_Van_Datum_Then_It_Saves_LidmaatschapWerdGeactiveerd()
    {
        var (session, registratie, lidmaatschap) = Given();

        await Handle(session, registratie.VCode, lidmaatschap.LidmaatschapId, today: Van);

        session.ShouldHaveSavedExact(new LidmaatschapWerdGeactiveerd(registratie.VCode, lidmaatschap.LidmaatschapId));
    }

    [Fact]
    public async ValueTask Before_The_Van_Datum_Then_It_Saves_Nothing()
    {
        var (session, registratie, lidmaatschap) = Given();

        await Handle(session, registratie.VCode, lidmaatschap.LidmaatschapId, today: Van.AddDays(-1));

        session.ShouldNotHaveAnySaves();
    }

    private static (
        AggregateSessionMock,
        VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd,
        Registratiedata.Lidmaatschap
    ) Given()
    {
        var fixture = new Fixture().CustomizeDomain();
        var registratie = fixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>();

        var lidmaatschap = new Registratiedata.Lidmaatschap(
            LidmaatschapId: 1,
            AndereVereniging: fixture.Create<VCode>(),
            AndereVerenigingNaam: "Gondor",
            DatumVan: Van,
            DatumTot: null,
            Identificatie: "GONDOR",
            Beschrijving: "Lid van de Raad van Gondor",
            Status: LidmaatschapStatus.Gepland.Value
        );

        var session = new AggregateSessionMock(
            new VerenigingState()
                .Apply(registratie)
                .Apply(new LidmaatschapWerdToegevoegd(registratie.VCode, lidmaatschap)),
            expectedLoadingDubbel: true
        );

        return (session, registratie, lidmaatschap);
    }

    private static Task<CommandResult> Handle(
        AggregateSessionMock session,
        string vCode,
        int lidmaatschapId,
        DateOnly today
    ) =>
        new ActualiseerLidmaatschapStatusCommandHandler(session, new ClockStub(today)).Handle(
            new CommandEnvelope<ActualiseerLidmaatschapStatusCommand>(
                new ActualiseerLidmaatschapStatusCommand(vCode, lidmaatschapId),
                CommandMetadata.ForDigitaalVlaanderenProcess
            )
        );
}
