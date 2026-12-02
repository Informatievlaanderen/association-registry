namespace AssociationRegistry.Test.When_RegistreerVerenigingZonderEigenRechtspersoonlijkheid.GeregistreerdNamens;

using AutoFixture;
using CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingZonderEigenRechtspersoonlijkheid;
using Common.AutoFixture;
using Common.Stubs.VCodeServices;
using Common.StubsMocksFakes.Faktories;
using DecentraalBeheer.Vereniging;
using Events;
using FluentAssertions;
using MartenDb.Transformers;
using Xunit;

/// <summary>
///     The vereniging from vr-namens is kept with the registration, so a later action can check who registered it.
/// </summary>
public class Given_Vr_Namens
{
    private readonly Fixture _fixture = new Fixture().CustomizeAdminApi();

    [Fact]
    public async Task Then_The_Event_Holds_The_Vereniging_From_Vr_Namens()
    {
        var namens = _fixture.Create<VCode>();

        var geregistreerd = await Registreer(namens);

        geregistreerd.GeregistreerdNamens.Should().Be(namens.Value);
    }

    [Fact]
    public async Task Then_The_State_Holds_The_Vereniging_From_Vr_Namens()
    {
        var namens = _fixture.Create<VCode>();

        var state = new VerenigingState().Apply(await Registreer(namens));

        state.GeregistreerdNamens.Should().Be(namens);
    }

    [Fact]
    public async Task Then_The_Persisted_Event_Keeps_The_Vereniging_From_Vr_Namens()
    {
        var namens = _fixture.Create<VCode>();
        var geregistreerd = await Registreer(namens);

        var persisted = new VerenigingZonderEigenRechtspersoonWerdGeregistreerdTransformer()
            .Transform(geregistreerd, geregistreerd.VCode)
            .TransformedEvent;

        persisted
            .Should()
            .BeOfType<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerdZonderPersoonsgegevens>()
            .Which.GeregistreerdNamens.Should()
            .Be(namens.Value);
    }

    [Fact]
    public async Task Without_Vr_Namens_Then_Nothing_Is_Kept()
    {
        var geregistreerd = await Registreer(geregistreerdNamens: null);

        geregistreerd.GeregistreerdNamens.Should().BeNull();
        new VerenigingState().Apply(geregistreerd).GeregistreerdNamens.Should().BeNull();
    }

    [Fact]
    public void Given_An_Event_From_Before_Vr_Namens_Was_Kept_Then_The_State_Has_None()
    {
        var geregistreerd = _fixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            GeregistreerdNamens = null,
        };

        new VerenigingState().Apply(geregistreerd).GeregistreerdNamens.Should().BeNull();
    }

    private async Task<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> Registreer(
        VCode? geregistreerdNamens
    )
    {
        var clock = Faktory.New().Clock.Stub(DateOnly.FromDateTime(DateTime.Today.AddDays(-5)));
        var command = _fixture.Create<RegistreerVerenigingZonderEigenRechtspersoonlijkheidCommand>() with
        {
            Startdatum = Datum.Create(clock.Today),
        };

        var vereniging = await Vereniging.RegistreerVerenigingZonderEigenRechtspersoonlijkheid(
            new RegistratieDataVerenigingZonderEigenRechtspersoonlijkheid(
                command.Naam,
                command.KorteNaam,
                command.KorteBeschrijving,
                command.Startdatum,
                command.Doelgroep,
                command.IsUitgeschrevenUitPubliekeDatastroom,
                command.Contactgegevens,
                command.Locaties,
                command.Vertegenwoordigers,
                command.HoofdactiviteitenVerenigingsloket,
                command.Werkingsgebieden,
                command.Bankrekeningnummers
            ),
            potentialDuplicatesSkipped: false,
            bevestigingsToken: string.Empty,
            new StubVCodeService(_fixture.Create<VCode>()),
            clock,
            geregistreerdNamens
        );

        return vereniging
            .UncommittedEvents.OfType<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>()
            .Single();
    }
}
