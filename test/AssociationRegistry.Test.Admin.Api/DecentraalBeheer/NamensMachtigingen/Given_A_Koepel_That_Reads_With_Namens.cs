namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.NamensMachtigingen;

using AssociationRegistry.Admin.Api.Queries;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;
using AssociationRegistry.Events;
using FluentAssertions;
using Xunit;
using static Relatieaanvragen.Verenigingen;

/// <summary>
///     Reading follows the rules for writing (<see cref="Given_A_Command_With_Namens" />), from the event store: the
///     koepel is identified as koepel and accepted the privacyverklaring. Like on the write side, an unknown, verwijderde
///     or dubbele koepel cannot act; a gestopte can act for itself, but not as koepel for its leden and subverenigingen.
/// </summary>
public class Given_A_Koepel_That_Reads_With_Namens
{
    private static VerenigingState KoepelMetPrivacyverklaring() =>
        Koepel(KoepelA).Apply(new KoepelPrivacyverklaringWerdGeaccepteerd(KoepelA.Value));

    private static VerenigingState GestopteKoepel() =>
        KoepelMetPrivacyverklaring() with
        {
            VerenigingStatus = VerenigingStatus.Gestopt,
        };

    public static TheoryData<VerenigingState> KanHandelen => new() { KoepelMetPrivacyverklaring() };

    public static TheoryData<VerenigingState> KanNietHandelen =>
        new()
        {
            KoepelMetPrivacyverklaring() with
            {
                IsVerwijderd = true,
            },
            KoepelMetPrivacyverklaring() with
            {
                VerenigingStatus = new VerenigingStatus.StatusDubbel(VerenigingC, VerenigingStatus.Actief),
            },
        };

    public static TheoryData<VerenigingState> KanNietHandelenAlsKoepel =>
        new()
        {
            Koepel(KoepelA),
            KboVereniging(KoepelA),
            OnbekendOfHetEenKoepelIs(KoepelA),
            GeenKoepel(KoepelA),
            GestopteKoepel(),
        };

    [Theory]
    [MemberData(nameof(KanHandelen))]
    public void Then_It_Can_Act(VerenigingState koepel)
    {
        NamensLeesmachtiging.KanHandelen(koepel).Should().BeTrue();
        NamensMachtiging.KanHandelenAlsKoepel(koepel).Should().BeTrue();
    }

    [Theory]
    [MemberData(nameof(KanNietHandelen))]
    public void Then_It_Cannot_Act(VerenigingState koepel) =>
        NamensLeesmachtiging.KanHandelen(koepel).Should().BeFalse();

    [Fact]
    public void Without_A_Stream_Then_It_Cannot_Act() => NamensLeesmachtiging.KanHandelen(null).Should().BeFalse();

    [Theory]
    [MemberData(nameof(KanNietHandelenAlsKoepel))]
    public void Without_Privacyverklaring_Or_Koepelstatus_Koepel_Or_When_Gestopt_Then_It_Cannot_Act_As_Koepel(
        VerenigingState koepel
    ) => NamensMachtiging.KanHandelenAlsKoepel(koepel).Should().BeFalse();

    [Fact]
    public void Gestopt_Then_It_Can_Still_Act_For_Itself()
    {
        var koepel = GestopteKoepel();

        NamensLeesmachtiging.KanHandelen(koepel).Should().BeTrue();
        NamensMachtiging.Create(koepel, koepel, new DateOnly(2026, 12, 16)).Vereniging.Should().Be(KoepelA);
    }
}
