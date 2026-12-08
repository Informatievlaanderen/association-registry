namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using FluentAssertions;
using Xunit;

/// <summary>K6: an open subverenigingsaanvraag counts as the subvereniging it asks, with any koepel.</summary>
public class Given_An_Open_Subverenigingsaanvraag
{
    private static readonly RelatieaanvraagId AanvraagId = RelatieaanvraagId.Create(7);

    [Fact]
    public async ValueTask Then_It_Throws_VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden()
    {
        var context = new VoegLidmaatschapToeContext(
            Verenigingen.Vzer(Verenigingen.VerenigingC),
            Verenigingen.Koepel(Verenigingen.KoepelA),
            OpenRelatieaanvragen.Geen with
            {
                Subverenigingsaanvraag = new OpenRelatieaanvraag(AanvraagId, RelatieType.Subvereniging),
            }
        );

        var exception = await Assert.ThrowsAsync<VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden>(() =>
            context.Handle()
        );

        exception
            .Message.Should()
            .Be(
                string.Format(
                    ExceptionMessages.VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden,
                    AanvraagId.Value
                )
            );
        context.Repository.Requested.Should().Equal((Verenigingen.KoepelA, Verenigingen.VerenigingC));
        context.ShouldNotHaveSaved();
    }

    [Fact]
    public async ValueTask With_An_Open_Lidmaatschapsaanvraag_At_Another_Koepel_Then_It_Saves_A_Lidmaatschap()
    {
        var context = new VoegLidmaatschapToeContext(
            Verenigingen.Vzer(Verenigingen.VerenigingC),
            Verenigingen.Koepel(Verenigingen.KoepelA),
            OpenRelatieaanvragen.Geen with
            {
                Lidmaatschapsaanvragen = [new OpenRelatieaanvraag(AanvraagId, RelatieType.Lidmaatschap)],
            }
        );

        await context.Handle();

        context.ShouldHaveSaved(lidmaatschapId: 1);
    }
}
