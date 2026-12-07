namespace AssociationRegistry.Test.Lidmaatschappen.When_Adding_A_Lidmaatschap;

using AssociationRegistry.Test.Common.AutoFixture;
using AutoFixture;
using DecentraalBeheer.Vereniging;
using FluentAssertions;
using Xunit;
using Geldigheidsperiode = AssociationRegistry.Geldigheidsperiode;

/// <summary>Today is 15 June 2025: the job of the scheduled host is not needed for a new lidmaatschap.</summary>
public class Then_The_Status_Is_Set_At_Once
{
    private static readonly DateOnly Today = new(2025, 6, 15);

    [Theory]
    [InlineData("2025-07-01", "2025-12-31", LidmaatschapStatus.Labels.Gepland)]
    [InlineData("2025-06-15", "2025-12-31", LidmaatschapStatus.Labels.Actief)]
    [InlineData("2024-01-01", "2024-12-31", LidmaatschapStatus.Labels.Verlopen)]
    public void Then_The_Lidmaatschap_Gets_The_Status_Of_Today(string van, string tot, string expected)
    {
        var fixture = new Fixture().CustomizeDomain();

        var toeTeVoegenLidmaatschap = fixture.Create<ToeTeVoegenLidmaatschap>() with
        {
            Geldigheidsperiode = new Geldigheidsperiode(
                new GeldigVan(DateOnly.Parse(van)),
                new GeldigTot(DateOnly.Parse(tot))
            ),
        };

        var actual = Lidmaatschappen.Empty.VoegToe(toeTeVoegenLidmaatschap, Today);

        actual.Status.Value.Should().Be(expected);
    }
}
