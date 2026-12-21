namespace AssociationRegistry.Test.When_Saving_A_New_Stream_That_Already_Exists;

using AssociationRegistry.EventStore.ConflictResolution;
using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.Framework;
using Events;
using FluentAssertions;
using Marten;
using Marten.Exceptions;
using MartenDb.BankrekeningnummerPersoonsgegevens;
using MartenDb.Store;
using MartenDb.Transformers;
using MartenDb.VertegenwoordigerPersoonsgegevens;
using Microsoft.Extensions.Logging.Abstractions;
using NodaTime;
using Persoonsgegevens;
using Xunit;

public class Given_The_Same_Session_Saves_Another_StreamFixture : IAsyncLifetime
{
    public IDocumentStore Store { get; private set; } = default!;

    public async ValueTask InitializeAsync() =>
        Store = await TestDocumentStoreFactory.CreateAsync(nameof(Given_The_Same_Session_Saves_Another_Stream));

    public async ValueTask DisposeAsync() => await Store.DisposeAsync();
}

/// <summary>
///     VR-10: starting the bewaartermijnen of a vereniging saves one new stream per vertegenwoordiger on one session.
///     A stream that already exists may not make the next ones fail.
/// </summary>
public class Given_The_Same_Session_Saves_Another_Stream(Given_The_Same_Session_Saves_Another_StreamFixture fixture)
    : IClassFixture<Given_The_Same_Session_Saves_Another_StreamFixture>
{
    private static readonly CommandMetadata Metadata = new("test", Instant.MinValue, Guid.NewGuid());

    [Fact]
    public async ValueTask Then_The_Collision_Is_Thrown_And_The_Next_Stream_Is_Saved()
    {
        var bestaand = $"bestaand-{Guid.NewGuid()}";
        var nieuw = $"nieuw-{Guid.NewGuid()}";

        await using (var session = fixture.Store.LightweightSession())
            await CreateEventStore(session).SaveNew(bestaand, Metadata, CancellationToken.None, [Event(bestaand)]);

        await using (var session = fixture.Store.LightweightSession())
        {
            var eventStore = CreateEventStore(session);

            var opnieuw = () => eventStore.SaveNew(bestaand, Metadata, CancellationToken.None, [Event(bestaand)]);
            await opnieuw.Should().ThrowAsync<ExistingStreamIdCollisionException>();

            await eventStore.SaveNew(nieuw, Metadata, CancellationToken.None, [Event(nieuw)]);
        }

        await using var query = fixture.Store.QuerySession();
        (await query.Events.FetchStreamAsync(nieuw)).Should().ContainSingle();
        (await query.Events.FetchStreamAsync(bestaand)).Should().ContainSingle();
    }

    private static BewaartermijnWerdGestartV2 Event(string bewaartermijnId) =>
        new(bewaartermijnId, "V0000001", "Vertegenwoordigers", 1, Instant.MinValue, "test");

    private static EventStore CreateEventStore(IDocumentSession session) =>
        new(
            session,
            new EventConflictResolver([], []),
            new PersoonsgegevensProcessor(
                new PersoonsgegevensEventTransformers(),
                new VertegenwoordigerPersoonsgegevensRepository(
                    session,
                    new VertegenwoordigerPersoonsgegevensQuery(session)
                ),
                new BankrekeningnummerPersoonsgegevensRepository(
                    session,
                    new BankrekeningnummerPersoonsgegevensQuery(session)
                ),
                NullLogger<PersoonsgegevensProcessor>.Instance
            ),
            NullLogger<EventStore>.Instance
        );
}
