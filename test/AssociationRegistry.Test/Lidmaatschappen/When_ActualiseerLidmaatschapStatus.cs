namespace AssociationRegistry.Test.Lidmaatschappen;

using AssociationRegistry.Events;
using AssociationRegistry.Test.Common.AutoFixture;
using AutoFixture;
using DecentraalBeheer.Vereniging;
using FluentAssertions;
using Xunit;

/// <summary>
///     The vereniging is lid of Rohan. Today is 15 June 2025: the job of the scheduled host asks the vereniging for the
///     status of the lidmaatschap today.
/// </summary>
public class When_ActualiseerLidmaatschapStatus
{
    private static readonly DateOnly Today = new(2025, 6, 15);

    [Fact]
    public void Given_A_Gepland_Lidmaatschap_Whose_Van_Came_Then_It_Werd_Geactiveerd()
    {
        var (sut, lidmaatschap) = Vereniging(Today, null, LidmaatschapStatus.Gepland);

        sut.ActualiseerLidmaatschapStatus(new LidmaatschapId(lidmaatschap.LidmaatschapId), Today);

        sut.UncommittedEvents.Should()
            .BeEquivalentTo([new LidmaatschapWerdGeactiveerd(sut.VCode, lidmaatschap.LidmaatschapId)]);
    }

    [Fact]
    public void Given_An_Actief_Lidmaatschap_Whose_Tot_Passed_Then_It_Werd_Verlopen()
    {
        var (sut, lidmaatschap) = Vereniging(new DateOnly(2025, 1, 1), Today.AddDays(-1), LidmaatschapStatus.Actief);

        sut.ActualiseerLidmaatschapStatus(new LidmaatschapId(lidmaatschap.LidmaatschapId), Today);

        sut.UncommittedEvents.Should()
            .BeEquivalentTo([new LidmaatschapWerdVerlopen(sut.VCode, lidmaatschap.LidmaatschapId)]);
    }

    [Fact]
    public void Given_A_Gepland_Lidmaatschap_Whose_Tot_Already_Passed_Then_It_Werd_Verlopen()
    {
        var (sut, lidmaatschap) = Vereniging(Today.AddDays(-10), Today.AddDays(-1), LidmaatschapStatus.Gepland);

        sut.ActualiseerLidmaatschapStatus(new LidmaatschapId(lidmaatschap.LidmaatschapId), Today);

        sut.UncommittedEvents.Should()
            .BeEquivalentTo([new LidmaatschapWerdVerlopen(sut.VCode, lidmaatschap.LidmaatschapId)]);
    }

    [Fact]
    public void Given_An_Actief_Lidmaatschap_On_Its_Tot_Then_Nothing_Changes()
    {
        var (sut, lidmaatschap) = Vereniging(new DateOnly(2025, 1, 1), Today, LidmaatschapStatus.Actief);

        sut.ActualiseerLidmaatschapStatus(new LidmaatschapId(lidmaatschap.LidmaatschapId), Today);

        sut.UncommittedEvents.Should().BeEmpty();
    }

    [Fact]
    public void Given_A_Gepland_Lidmaatschap_Before_Its_Van_Then_Nothing_Changes()
    {
        var (sut, lidmaatschap) = Vereniging(Today.AddDays(1), null, LidmaatschapStatus.Gepland);

        sut.ActualiseerLidmaatschapStatus(new LidmaatschapId(lidmaatschap.LidmaatschapId), Today);

        sut.UncommittedEvents.Should().BeEmpty();
    }

    [Fact]
    public void Given_The_Command_Comes_Again_Then_Nothing_Changes()
    {
        var (sut, lidmaatschap) = Vereniging(Today, null, LidmaatschapStatus.Gepland);
        var lidmaatschapId = new LidmaatschapId(lidmaatschap.LidmaatschapId);

        sut.ActualiseerLidmaatschapStatus(lidmaatschapId, Today);
        sut.ActualiseerLidmaatschapStatus(lidmaatschapId, Today);

        sut.UncommittedEvents.Should().ContainSingle();
    }

    [Fact]
    public void Given_An_Unknown_Lidmaatschap_Then_Nothing_Changes()
    {
        var (sut, lidmaatschap) = Vereniging(Today, null, LidmaatschapStatus.Gepland);

        sut.ActualiseerLidmaatschapStatus(new LidmaatschapId(lidmaatschap.LidmaatschapId + 1), Today);

        sut.UncommittedEvents.Should().BeEmpty();
    }

    private static (VerenigingOfAnyKind Vereniging, Registratiedata.Lidmaatschap Lidmaatschap) Vereniging(
        DateOnly? van,
        DateOnly? tot,
        LidmaatschapStatus status
    )
    {
        var fixture = new Fixture().CustomizeDomain();
        var registratie = fixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>();

        var lidmaatschap = new Registratiedata.Lidmaatschap(
            LidmaatschapId: 1,
            AndereVereniging: fixture.Create<VCode>(),
            AndereVerenigingNaam: "Rohan",
            DatumVan: van,
            DatumTot: tot,
            Identificatie: "ROHAN",
            Beschrijving: "Lid van de Rohirrim",
            Status: status.Value
        );

        var vereniging = new VerenigingOfAnyKind();

        vereniging.Hydrate(
            new VerenigingState()
                .Apply(registratie)
                .Apply(new LidmaatschapWerdToegevoegd(registratie.VCode, lidmaatschap))
        );

        return (vereniging, lidmaatschap);
    }
}
