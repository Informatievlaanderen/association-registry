namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using FluentAssertions;
using Xunit;

/// <summary>K6: the andere vereniging of a lidmaatschap is a KBO-vereniging identified as koepel.</summary>
public class Given_AndereVereniging_Is_Geen_Koepel
{
    [Fact]
    public async ValueTask With_A_Vzer_Then_It_Throws_BeoogdeKoepelMoetKboVerenigingZijn()
    {
        var context = new VoegLidmaatschapToeContext(
            Verenigingen.Vzer(Verenigingen.VerenigingC),
            Verenigingen.Vzer(Verenigingen.KoepelA)
        );

        var exception = await Assert.ThrowsAsync<BeoogdeKoepelMoetKboVerenigingZijn>(() => context.Handle());

        exception.Message.Should().Be(ExceptionMessages.BeoogdeKoepelMoetKboVerenigingZijn);
        context.ShouldNotHaveSaved();
    }

    public static TheoryData<string> NietAlsKoepelGeidentificeerd =>
        [
            nameof(Verenigingen.KboVereniging),
            nameof(Verenigingen.OnbekendOfHetEenKoepelIs),
            nameof(Verenigingen.GeenKoepel),
        ];

    [Theory]
    [MemberData(nameof(NietAlsKoepelGeidentificeerd))]
    public async ValueTask Not_Identified_As_Koepel_Then_It_Throws_BeoogdeKoepelIsNietAlsKoepelGeidentificeerd(
        string koepelstatus
    )
    {
        var koepel = koepelstatus switch
        {
            nameof(Verenigingen.KboVereniging) => Verenigingen.KboVereniging(Verenigingen.KoepelA),
            nameof(Verenigingen.OnbekendOfHetEenKoepelIs) => Verenigingen.OnbekendOfHetEenKoepelIs(
                Verenigingen.KoepelA
            ),
            _ => Verenigingen.GeenKoepel(Verenigingen.KoepelA),
        };

        var context = new VoegLidmaatschapToeContext(Verenigingen.Vzer(Verenigingen.VerenigingC), koepel);

        var exception = await Assert.ThrowsAsync<BeoogdeKoepelIsNietAlsKoepelGeidentificeerd>(() => context.Handle());

        exception.Message.Should().Be(ExceptionMessages.BeoogdeKoepelIsNietAlsKoepelGeidentificeerd);
        context.ShouldNotHaveSaved();
    }
}
