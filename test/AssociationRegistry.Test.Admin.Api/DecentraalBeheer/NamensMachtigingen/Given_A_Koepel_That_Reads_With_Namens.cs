namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.NamensMachtigingen;

using AssociationRegistry.Admin.Api.Queries;
using AssociationRegistry.Admin.Schema.Constants;
using AssociationRegistry.Admin.Schema.Koepelrelaties;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;
using FluentAssertions;
using Xunit;

/// <summary>
///     Reading follows the rules for writing (<see cref="Given_A_Command_With_Namens" />): the koepel is identified as
///     koepel and accepted the privacyverklaring. Like on the write side, a dubbele koepel cannot act, a gestopte can.
/// </summary>
public class Given_A_Koepel_That_Reads_With_Namens
{
    private static KoepelgegevensDocument Koepel(
        string koepelstatus = Koepelstatus.Labels.Koepel,
        bool privacyVerklaringGeaccepteerd = true,
        string status = VerenigingStatus.Actief
    ) =>
        new()
        {
            VCode = "V0001001",
            Naam = "Raad van Gondor",
            Koepelstatus = koepelstatus,
            PrivacyVerklaringGeaccepteerd = privacyVerklaringGeaccepteerd,
            Status = status,
        };

    public static TheoryData<KoepelgegevensDocument> KanHandelen =>
        new() { Koepel(), Koepel(status: VerenigingStatus.Gestopt) };

    public static TheoryData<KoepelgegevensDocument> KanNietHandelen =>
        new()
        {
            Koepel(privacyVerklaringGeaccepteerd: false),
            Koepel(koepelstatus: Koepelstatus.Labels.GeenKoepel),
            Koepel(koepelstatus: Koepelstatus.Labels.Onbekend),
            Koepel(koepelstatus: Koepelstatus.Labels.NietBepaald),
            Koepel(status: VerenigingStatus.Dubbel),
        };

    [Theory]
    [MemberData(nameof(KanHandelen))]
    public void Then_It_Can_Act_As_Koepel(KoepelgegevensDocument koepel) =>
        NamensLeesmachtiging.KanHandelenAlsKoepel(koepel).Should().BeTrue();

    [Theory]
    [MemberData(nameof(KanNietHandelen))]
    public void Then_It_Cannot_Act_As_Koepel(KoepelgegevensDocument koepel) =>
        NamensLeesmachtiging.KanHandelenAlsKoepel(koepel).Should().BeFalse();

    [Fact]
    public void Without_Koepelgegevens_Then_It_Cannot_Act_As_Koepel() =>
        NamensLeesmachtiging.KanHandelenAlsKoepel(null).Should().BeFalse();
}
