namespace AssociationRegistry.Test.Lidmaatschappen.When_Wijzig_A_Lidmaatschap;

using AssociationRegistry.Test.Common.AutoFixture;
using AutoFixture;
using DecentraalBeheer.Vereniging;
using FluentAssertions;
using Xunit;
using Geldigheidsperiode = AssociationRegistry.Geldigheidsperiode;

/// <summary>Today is 15 June 2025. The lidmaatschap is actief until a wijziging moves its datums.</summary>
public class Then_The_Status_Is_Set_Again
{
    private static readonly DateOnly Today = new(2025, 6, 15);

    [Theory]
    [InlineData("2025-07-01", "2025-12-31", LidmaatschapStatus.Labels.Gepland)]
    [InlineData("2024-01-01", "2024-12-31", LidmaatschapStatus.Labels.Verlopen)]
    public void Given_New_Datums_Then_The_Lidmaatschap_Gets_The_Status_Of_Today(string van, string tot, string expected)
    {
        var fixture = new Fixture().CustomizeDomain();

        var bestaand = fixture.Create<Lidmaatschap>() with
        {
            Geldigheidsperiode = new Geldigheidsperiode(new GeldigVan(2025, 1, 1), new GeldigTot(2025, 12, 31)),
            Status = LidmaatschapStatus.Actief,
        };

        var command = fixture.Create<TeWijzigenLidmaatschap>() with
        {
            LidmaatschapId = bestaand.LidmaatschapId,
            GeldigVan = new GeldigVan(DateOnly.Parse(van)),
            GeldigTot = new GeldigTot(DateOnly.Parse(tot)),
        };

        var actual = Lidmaatschappen.Empty.Hydrate([bestaand]).Wijzig(command, Today);

        actual!.Status.Value.Should().Be(expected);
    }

    [Fact]
    public void Given_No_Changes_Then_Nothing_Changes_Even_When_The_Status_Is_Behind()
    {
        var fixture = new Fixture().CustomizeDomain();

        // The job did not run yet: the van-datum came, the lidmaatschap is still gepland.
        var bestaand = fixture.Create<Lidmaatschap>() with
        {
            Geldigheidsperiode = new Geldigheidsperiode(new GeldigVan(Today), new GeldigTot(2025, 12, 31)),
            Status = LidmaatschapStatus.Gepland,
        };

        var command = new TeWijzigenLidmaatschap(
            bestaand.LidmaatschapId,
            GeldigVan: null,
            GeldigTot: null,
            Identificatie: null,
            Beschrijving: bestaand.Beschrijving
        );

        var actual = Lidmaatschappen.Empty.Hydrate([bestaand]).Wijzig(command, Today);

        actual.Should().BeNull("the job sets the status, with its own event");
    }
}
