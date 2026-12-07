namespace AssociationRegistry.Test.Lidmaatschappen.When_Adding_A_Lidmaatschap;

using AssociationRegistry.Test.Common.AutoFixture;
using AssociationRegistry.Vereniging;
using AutoFixture;
using CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.VoegLidmaatschapToe;
using CommandHandling.DecentraalBeheer.Acties.Lidmaatschappen.WijzigLidmaatschap;
using DecentraalBeheer.Vereniging;
using FluentAssertions;
using Xunit;

public class Given_First_Attempt_Failed
{
    [Fact]
    public void Then_It_Maintains_Correct_Next_LidmaatschapId()
    {
        var fixture = new Fixture().CustomizeDomain();

        var andereVereniging = fixture.Create<VCode>();
        var bestaandLidmaatschap = fixture.Create<Lidmaatschap>() with
        {
            LidmaatschapId = new LidmaatschapId(1),
            AndereVereniging = andereVereniging,
            Geldigheidsperiode = Geldigheidsperiode.Infinity,
        };
        var toeTeVoegenLidmaatschap = fixture.Create<ToeTeVoegenLidmaatschap>() with
        {
            AndereVereniging = fixture.Create<VCode>(),
            Geldigheidsperiode = Geldigheidsperiode.Infinity,
        };

        var sut = Lidmaatschappen.Empty.Hydrate([bestaandLidmaatschap]);

        sut.Wijzig(
            fixture.Create<TeWijzigenLidmaatschap>() with
            {
                LidmaatschapId = bestaandLidmaatschap.LidmaatschapId,
            },
            new DateOnly(2025, 1, 1)
        );

        var lidmaatschap = sut.VoegToe(toeTeVoegenLidmaatschap, new DateOnly(2025, 1, 1));

        lidmaatschap.LidmaatschapId.Should().Be(new LidmaatschapId(2));
    }
}
