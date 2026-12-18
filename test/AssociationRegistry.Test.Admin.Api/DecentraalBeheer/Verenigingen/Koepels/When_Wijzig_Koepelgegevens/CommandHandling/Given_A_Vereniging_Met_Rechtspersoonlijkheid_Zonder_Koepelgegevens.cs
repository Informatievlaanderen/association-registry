namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Koepels.When_Wijzig_Koepelgegevens.CommandHandling;

using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.Events;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Common.Scenarios.CommandHandling.VerenigingMetRechtspersoonlijkheid;
using FluentAssertions;
using Xunit;

public class Given_A_Vereniging_Met_Rechtspersoonlijkheid_Zonder_Koepelgegevens
{
    private readonly VerenigingMetRechtspersoonlijkheidWerdGeregistreerdScenario _scenario = new();

    [Fact]
    public async ValueTask With_Koepel_Then_It_Saves_VerenigingWerdGeidentificeerdAlsKoepel()
    {
        var ctx = await WijzigKoepelgegevensContext.Given(_scenario).When(koepelstatus: Koepelstatus.Koepel);

        ctx.ShouldHaveSaved(new VerenigingWerdGeidentificeerdAlsKoepel(_scenario.VCode.Value));
    }

    [Fact]
    public async ValueTask With_GeenKoepel_Then_It_Saves_VerenigingWerdGeidentificeerdAlsGeenKoepel()
    {
        var ctx = await WijzigKoepelgegevensContext.Given(_scenario).When(koepelstatus: Koepelstatus.GeenKoepel);

        ctx.ShouldHaveSaved(new VerenigingWerdGeidentificeerdAlsGeenKoepel(_scenario.VCode.Value));
    }

    [Fact]
    public async ValueTask With_Onbekend_Then_It_Saves_KoepelstatusWerdTerugGezetNaarOnbekend()
    {
        var ctx = await WijzigKoepelgegevensContext.Given(_scenario).When(koepelstatus: Koepelstatus.Onbekend);

        ctx.ShouldHaveSaved(new KoepelstatusWerdTerugGezetNaarOnbekend(_scenario.VCode.Value));
    }

    // NietBepaald is enkel de beginwaarde: ook wie al NietBepaald is, kan het niet kiezen.
    [Fact]
    public async ValueTask With_NietBepaald_Then_It_Throws_KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden()
    {
        var ctx = WijzigKoepelgegevensContext.Given(_scenario);

        await Assert.ThrowsAsync<KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden>(async () =>
            await ctx.When(koepelstatus: Koepelstatus.NietBepaald)
        );

        ctx.ShouldNotHaveSavedAnyEvents();
    }
}
