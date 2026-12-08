namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Lidmaatschap.When_Adding_Lidmaatschap.CommandHandling;

using AssociationRegistry.DecentraalBeheer.Relatieaanvragen.Exceptions;
using AssociationRegistry.Resources;
using AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Relatieaanvragen;
using FluentAssertions;
using Xunit;

/// <summary>V4: a subvereniging cannot become lid of any koepel, as with a lidmaatschapsaanvraag.</summary>
public class Given_Vereniging_Is_Subvereniging_Of_Another_Koepel
{
    [Fact]
    public async ValueTask Then_It_Throws_SubverenigingKanGeenLidWorden()
    {
        var context = new VoegLidmaatschapToeContext(
            Verenigingen.Vzer(Verenigingen.VerenigingC).AlsSubverenigingVan(Verenigingen.KoepelB),
            Verenigingen.Koepel(Verenigingen.KoepelA)
        );

        var exception = await Assert.ThrowsAsync<SubverenigingKanGeenLidWorden>(() => context.Handle());

        exception.Message.Should().Be(ExceptionMessages.SubverenigingKanGeenLidWorden);
        context.ShouldNotHaveSaved();
    }
}
