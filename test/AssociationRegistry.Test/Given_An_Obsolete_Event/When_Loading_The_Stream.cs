namespace AssociationRegistry.Test.Given_An_Obsolete_Event;

using AutoFixture;
using Common.AutoFixture;
using Common.Framework;
using DecentraalBeheer.Vereniging;
using Events;
using FluentAssertions;
using Xunit;

/// <summary>
///     The privacyverklaring was dropped (2026-12-16), but its events can be in the event store. Marten throws
///     UnknownEventTypeException for an event whose class no longer exists, so the classes stay: a stream with such an
///     event must still load, and the event changes nothing.
/// </summary>
public class When_Loading_The_Stream
{
    [Fact]
    public async Task Then_The_Privacyverklaring_Events_Change_Nothing()
    {
        var fixture = new Fixture().CustomizeAdminApi();
        var geregistreerd = fixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>();
        var naamWerdGewijzigd = new NaamWerdGewijzigdInKbo("De Gouden Kroon");

        await using var store = await TestDocumentStoreFactory.CreateAsync("obsolete_privacyverklaring_events");

        await using (var session = store.LightweightSession())
        {
#pragma warning disable CS0612 // obsolete: exactly what this test is about
            session.Events.StartStream(
                geregistreerd.VCode,
                geregistreerd,
                new VerenigingWerdGeidentificeerdAlsKoepel(geregistreerd.VCode),
                new KoepelPrivacyverklaringWerdGeaccepteerd(geregistreerd.VCode),
                new KoepelPrivacyverklaringWerdIngetrokken(geregistreerd.VCode),
                naamWerdGewijzigd
            );
#pragma warning restore CS0612
            await session.SaveChangesAsync();
        }

        await using var query = store.QuerySession();

        var vereniging = await query.Events.AggregateStreamAsync<VerenigingState>(geregistreerd.VCode);

        vereniging!.Version.Should().Be(5);
        vereniging.Koepelgegevens.Koepelstatus.IsKoepel.Should().BeTrue();
        vereniging.Naam.ToString().Should().Be(naamWerdGewijzigd.Naam);
    }
}
