namespace AssociationRegistry.Test.Lidmaatschappen;

using DecentraalBeheer.Vereniging;
using FluentAssertions;
using Xunit;
using Geldigheidsperiode = AssociationRegistry.Geldigheidsperiode;

/// <summary>Today is 15 June 2025. Van and tot both belong to the lidmaatschap.</summary>
public class When_Bepalen_LidmaatschapStatus
{
    private static readonly DateOnly Today = new(2025, 6, 15);

    [Theory]
    [InlineData("2025-06-16", null, LidmaatschapStatus.Labels.Gepland)]
    [InlineData("2025-06-16", "2025-07-01", LidmaatschapStatus.Labels.Gepland)]
    [InlineData("2025-06-15", null, LidmaatschapStatus.Labels.Actief)]
    [InlineData("2025-01-01", "2025-06-15", LidmaatschapStatus.Labels.Actief)]
    [InlineData(null, null, LidmaatschapStatus.Labels.Actief)]
    [InlineData(null, "2025-06-15", LidmaatschapStatus.Labels.Actief)]
    [InlineData("2025-01-01", "2025-06-14", LidmaatschapStatus.Labels.Verlopen)]
    [InlineData(null, "2025-06-14", LidmaatschapStatus.Labels.Verlopen)]
    public void Then_The_Status_Follows_From_The_Geldigheidsperiode(string? van, string? tot, string expected)
    {
        var geldigheidsperiode = new Geldigheidsperiode(
            new GeldigVan(van is null ? null : DateOnly.Parse(van)),
            new GeldigTot(tot is null ? null : DateOnly.Parse(tot))
        );

        LidmaatschapStatus.Bepaal(geldigheidsperiode, Today).Value.Should().Be(expected);
    }

    [Fact]
    public void Then_Hydrate_Returns_The_Known_Instance()
    {
        foreach (var status in LidmaatschapStatus.All)
            LidmaatschapStatus.Hydrate(status.Value).Should().BeSameAs(status);
    }
}
