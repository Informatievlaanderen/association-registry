namespace AssociationRegistry.Test.Bewaartermijnen;

using AutoFixture;
using Common.AutoFixture;
using DecentraalBeheer.Vereniging;
using Events;
using FluentAssertions;
using Xunit;

/// <summary>The rule the purge and the annulering decide on, whatever started the bewaartermijn.</summary>
public class When_Checking_If_Persoonsgegevens_May_Be_Deleted
{
    private readonly Fixture _fixture = new Fixture().CustomizeDomain();
    private readonly VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd _registratie;
    private readonly int _vertegenwoordigerId;

    public When_Checking_If_Persoonsgegevens_May_Be_Deleted()
    {
        _registratie = _fixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>();
        _vertegenwoordigerId = _registratie.Vertegenwoordigers.First().VertegenwoordigerId;
    }

    private VerenigingState Actief => new VerenigingState().Apply(_registratie);

    private VerenigingState Gestopt => Actief.Apply(_fixture.Create<VerenigingWerdGestopt>());

    [Fact]
    public void Given_A_Vertegenwoordiger_Of_An_Active_Vereniging_Then_Not() =>
        Actief.MayDeletePersoonsgegevensOf(_vertegenwoordigerId).Should().BeFalse();

    [Fact]
    public void Given_A_Removed_Vertegenwoordiger_Then_Yes() =>
        Actief
            .Apply(
                _fixture.Create<VertegenwoordigerWerdVerwijderd>() with
                {
                    VertegenwoordigerId = _vertegenwoordigerId,
                }
            )
            .MayDeletePersoonsgegevensOf(_vertegenwoordigerId)
            .Should()
            .BeTrue();

    [Fact]
    public void Given_A_Gestopte_Vereniging_Then_Yes() =>
        Gestopt.MayDeletePersoonsgegevensOf(_vertegenwoordigerId).Should().BeTrue();

    [Fact]
    public void Given_A_Gestopte_Vereniging_Later_Marked_As_Dubbel_Then_Yes() =>
        Gestopt
            .Apply(new VerenigingWerdGemarkeerdAlsDubbelVan(_registratie.VCode, _fixture.Create<VCode>()))
            .MayDeletePersoonsgegevensOf(_vertegenwoordigerId)
            .Should()
            .BeTrue();

    [Fact]
    public void Given_An_Active_Vereniging_Marked_As_Dubbel_Then_Not() =>
        Actief
            .Apply(new VerenigingWerdGemarkeerdAlsDubbelVan(_registratie.VCode, _fixture.Create<VCode>()))
            .MayDeletePersoonsgegevensOf(_vertegenwoordigerId)
            .Should()
            .BeFalse();

    [Fact]
    public void Given_A_Verwijderde_Vereniging_Then_Yes() =>
        Actief
            .Apply(_fixture.Create<VerenigingWerdVerwijderd>())
            .MayDeletePersoonsgegevensOf(_vertegenwoordigerId)
            .Should()
            .BeTrue();

    [Fact]
    public void Given_A_Stopzetting_In_Kbo_Corrected_To_Actief_Then_Not() =>
        Actief
            .Apply(new VerenigingWerdGestoptInKBO(new DateOnly(2020, 1, 1)))
            .Apply(new KBOStatusWerdGecorrigeerdNaarActief(_registratie.VCode))
            .MayDeletePersoonsgegevensOf(_vertegenwoordigerId)
            .Should()
            .BeFalse();
}
