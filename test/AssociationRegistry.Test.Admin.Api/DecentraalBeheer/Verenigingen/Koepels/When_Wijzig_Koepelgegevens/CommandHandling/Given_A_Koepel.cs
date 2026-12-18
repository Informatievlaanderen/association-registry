namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Koepels.When_Wijzig_Koepelgegevens.CommandHandling;

using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.Events;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingMetRechtspersoonlijkheid;
using FluentAssertions;
using Xunit;

public class Given_A_Koepel
{
    private readonly VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario _scenario;

    public Given_A_Koepel()
    {
        _scenario = new VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario();

        _scenario.additionalEvents.Add(new VerenigingWerdGeidentificeerdAlsKoepel(_scenario.VCode.Value));
    }

    [Fact]
    public async ValueTask With_Koepel_Then_It_Saves_Nothing()
    {
        var ctx = await WijzigKoepelgegevensContext.Given(_scenario).When(koepelstatus: Koepelstatus.Koepel);

        ctx.ShouldNotHaveSavedAnyEvents();
    }

    [Fact]
    public async ValueTask With_GeenKoepel_Then_It_Saves_VerenigingWerdGeidentificeerdAlsGeenKoepel()
    {
        var ctx = await WijzigKoepelgegevensContext.Given(_scenario).When(koepelstatus: Koepelstatus.GeenKoepel);

        ctx.ShouldHaveSaved(new VerenigingWerdGeidentificeerdAlsGeenKoepel(_scenario.VCode.Value));
    }

    // The privacyverklaring was dropped (2026-12-16): its old events change nothing, and nothing is saved for it.
    [Fact]
    public async ValueTask That_Accepted_The_Old_Privacyverklaring_With_GeenKoepel_Then_It_Only_Saves_VerenigingWerdGeidentificeerdAlsGeenKoepel()
    {
#pragma warning disable CS0612
        _scenario.additionalEvents.Add(new KoepelPrivacyverklaringWerdGeaccepteerd(_scenario.VCode.Value));
#pragma warning restore CS0612

        var ctx = await WijzigKoepelgegevensContext.Given(_scenario).When(koepelstatus: Koepelstatus.GeenKoepel);

        ctx.ShouldHaveSaved(new VerenigingWerdGeidentificeerdAlsGeenKoepel(_scenario.VCode.Value));
    }

    [Fact]
    public async ValueTask With_Onbekend_Then_It_Saves_KoepelstatusWerdTerugGezetNaarOnbekend()
    {
        var ctx = await WijzigKoepelgegevensContext.Given(_scenario).When(koepelstatus: Koepelstatus.Onbekend);

        ctx.ShouldHaveSaved(new KoepelstatusWerdTerugGezetNaarOnbekend(_scenario.VCode.Value));
    }

    [Fact]
    public async ValueTask With_NietBepaald_Then_It_Throws_KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden()
    {
        var ctx = WijzigKoepelgegevensContext.Given(_scenario);

        var exception = await Assert.ThrowsAsync<KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden>(async () =>
            await ctx.When(koepelstatus: Koepelstatus.NietBepaald)
        );

        exception
            .Message.Should()
            .Be(
                string.Format(
                    ExceptionMessages.KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden,
                    Koepelstatus.Labels.NietBepaald,
                    Koepelstatus.Labels.Onbekend
                )
            );
        ctx.ShouldNotHaveSavedAnyEvents();
    }
}
