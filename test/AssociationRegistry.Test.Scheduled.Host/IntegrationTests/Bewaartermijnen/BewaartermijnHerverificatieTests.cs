namespace AssociationRegistry.Test.Scheduled.Host.IntegrationTests.Bewaartermijnen;

using Admin.Schema.Persoonsgegevens;
using AssociationRegistry.Framework;
using AutoFixture;
using CommandHandling.Bewaartermijnen.Acties.Annuleren;
using CommandHandling.Bewaartermijnen.Acties.Start;
using CommandHandling.Bewaartermijnen.Acties.Verlopen;
using Common.AutoFixture;
using Common.Framework;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Bewaartermijnen;
using DecentraalBeheer.Vereniging.Bewaartermijnen.Messages;
using Events;
using EventStore.ConflictResolution;
using FluentAssertions;
using Integrations.Slack;
using Marten;
using MartenDb.BankrekeningnummerPersoonsgegevens;
using MartenDb.Store;
using MartenDb.Transformers;
using MartenDb.Upcasters.Persoonsgegevens;
using MartenDb.VertegenwoordigerPersoonsgegevens;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NodaTime;
using Xunit;

public class BewaartermijnHerverificatieFixture : IAsyncLifetime
{
    public IDocumentStore Store { get; private set; } = null!;

    // With the upcasters: the event store saves the vertegenwoordigers without their persoonsgegevens.
    public async ValueTask InitializeAsync() =>
        Store = await TestDocumentStoreFactory.CreateAsync(
            nameof(BewaartermijnHerverificatieTests),
            options => options.UpcastEvents(() => Store.QuerySession())
        );

    public async ValueTask DisposeAsync() => await Store.DisposeAsync();
}

/// <summary>
///     Deleting persoonsgegevens decides on the vereniging as it is when the bewaartermijn expires, and a
///     correction naar actief annuleert the bewaartermijnen of who is still vertegenwoordiger. With the real handlers,
///     each in its own session like one message. Every test has its own vereniging.
/// </summary>
public class BewaartermijnHerverificatieTests(BewaartermijnHerverificatieFixture fixture)
    : IClassFixture<BewaartermijnHerverificatieFixture>
{
    private const int Eerste = 1;
    private const int Tweede = 2;

    private static readonly Instant Verstreken = Instant.FromUtc(2020, 1, 1, 0, 0);
    private static readonly Instant Toekomst = SystemClock.Instance.GetCurrentInstant().Plus(Duration.FromDays(365));

    private readonly Fixture _autoFixture = new Fixture().CustomizeAdminApi();
    private readonly Mock<INotifier> _notifier = new();

    [Fact]
    public async ValueTask Gestopt_Then_Gecorrigeerd_Naar_Actief_Annuleert_And_Nothing_Is_Deleted()
    {
        var vCode = await GivenKboVereniging();
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2020, 1, 1)));
        await StartBewaartermijnen(vCode, Verstreken, BewaartermijnReden.VerenigingWerdGestoptInKbo);
        await Append(vCode, new KBOStatusWerdGecorrigeerdNaarActief(vCode));

        await Annuleer(vCode);
        await Verloop(vCode, Eerste);

        (await LoadBewaartermijn(vCode, Eerste))!.Status.Should().Be(BewaartermijnStatus.Geannuleerd);
        (await LoadBewaartermijn(vCode, Tweede))!.Status.Should().Be(BewaartermijnStatus.Geannuleerd);
        (await HeeftPersoonsgegevens(vCode, Eerste)).Should().BeTrue();
        (await IsGeanonimiseerd(vCode, Eerste)).Should().BeFalse();
    }

    /// <summary>The correction was handled before this fix was deployed: the purge annuleert it itself.</summary>
    [Fact]
    public async ValueTask Gecorrigeerd_Naar_Actief_Without_Annulering_The_Purge_Annuleert()
    {
        var vCode = await GivenKboVereniging();
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2020, 1, 1)));
        await StartBewaartermijnen(vCode, Verstreken, BewaartermijnReden.VerenigingWerdGestoptInKbo);
        await Append(vCode, new KBOStatusWerdGecorrigeerdNaarActief(vCode));

        await Verloop(vCode, Eerste);

        var bewaartermijn = await LoadBewaartermijn(vCode, Eerste);
        bewaartermijn!.Status.Should().Be(BewaartermijnStatus.Geannuleerd);
        (await HeeftPersoonsgegevens(vCode, Eerste)).Should().BeTrue();
        (await IsGeanonimiseerd(vCode, Eerste)).Should().BeFalse();
    }

    [Fact]
    public async ValueTask Gestopt_Again_After_A_Correction_Starts_Again_With_The_New_Vervaldag()
    {
        var vCode = await GivenKboVereniging();
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2020, 1, 1)));
        await StartBewaartermijnen(vCode, Verstreken, BewaartermijnReden.VerenigingWerdGestoptInKbo);
        await Append(vCode, new KBOStatusWerdGecorrigeerdNaarActief(vCode));
        await Annuleer(vCode);

        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2026, 1, 1)));
        await StartBewaartermijnen(vCode, Toekomst, BewaartermijnReden.VerenigingWerdGestoptInKbo);
        await Verloop(vCode, Eerste);

        var bewaartermijn = await LoadBewaartermijn(vCode, Eerste);
        bewaartermijn!.Status.Should().Be(BewaartermijnStatus.Gepland);
        bewaartermijn.Vervaldag.Should().Be(Toekomst);
        (await HeeftPersoonsgegevens(vCode, Eerste)).Should().BeTrue();
        _notifier.Invocations.Should().BeEmpty();
    }

    [Fact]
    public async ValueTask Overleden_After_A_Correction_Keeps_The_Bewaartermijn_And_Is_Deleted()
    {
        var vCode = await GivenKboVereniging();
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2020, 1, 1)));
        await StartBewaartermijnen(vCode, Verstreken, BewaartermijnReden.VerenigingWerdGestoptInKbo);
        await Append(vCode, new KBOStatusWerdGecorrigeerdNaarActief(vCode));
        await Append(
            vCode,
            _autoFixture.Create<KszSyncHeeftVertegenwoordigerAangeduidAlsOverleden>() with
            {
                VertegenwoordigerId = Eerste,
            }
        );

        await Annuleer(vCode);
        await Verloop(vCode, Eerste);

        (await LoadBewaartermijn(vCode, Eerste))!.Status.Should().Be(BewaartermijnStatus.Verlopen);
        (await LoadBewaartermijn(vCode, Tweede))!.Status.Should().Be(BewaartermijnStatus.Geannuleerd);
        (await HeeftPersoonsgegevens(vCode, Eerste)).Should().BeFalse();
        (await IsGeanonimiseerd(vCode, Eerste)).Should().BeTrue();
        (await HeeftPersoonsgegevens(vCode, Tweede)).Should().BeTrue();
    }

    [Fact]
    public async ValueTask Still_Gestopt_Is_Deleted()
    {
        var vCode = await GivenKboVereniging();
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2020, 1, 1)));
        await StartBewaartermijnen(vCode, Verstreken, BewaartermijnReden.VerenigingWerdGestoptInKbo);

        await Verloop(vCode, Eerste);
        await Verloop(vCode, Eerste);

        (await LoadBewaartermijn(vCode, Eerste))!.Status.Should().Be(BewaartermijnStatus.Verlopen);
        (await HeeftPersoonsgegevens(vCode, Eerste)).Should().BeFalse();
        (await CountGeanonimiseerd(vCode, Eerste)).Should().Be(1, "a second run does nothing");
        (await HeeftPersoonsgegevens(vCode, Tweede)).Should().BeTrue();
    }

    /// <summary>The projection may still show the old vervaldag; the stream decides.</summary>
    [Fact]
    public async ValueTask A_Vervaldag_In_The_Future_On_The_Stream_Deletes_Nothing()
    {
        var vCode = await GivenKboVereniging();
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2026, 1, 1)));
        await StartBewaartermijnen(vCode, Toekomst, BewaartermijnReden.VerenigingWerdGestoptInKbo);

        await Verloop(vCode, Eerste);

        (await LoadBewaartermijn(vCode, Eerste))!.Status.Should().Be(BewaartermijnStatus.Gepland);
        (await HeeftPersoonsgegevens(vCode, Eerste)).Should().BeTrue();
    }

    /// <summary>The annulering is handled after the vereniging was gestopt again: nothing is geannuleerd.</summary>
    [Fact]
    public async ValueTask Annuleren_When_Gestopt_Again_Annuleert_Nothing()
    {
        var vCode = await GivenKboVereniging();
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2020, 1, 1)));
        await StartBewaartermijnen(vCode, Verstreken, BewaartermijnReden.VerenigingWerdGestoptInKbo);
        await Append(vCode, new KBOStatusWerdGecorrigeerdNaarActief(vCode));
        await Append(vCode, new VerenigingWerdGestoptInKBO(new DateOnly(2026, 1, 1)));

        await Annuleer(vCode);

        (await LoadBewaartermijn(vCode, Eerste))!.Status.Should().Be(BewaartermijnStatus.Gepland);
    }

    private async Task<string> GivenKboVereniging()
    {
        var registratie = _autoFixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>();

#pragma warning disable CS0618 // the upcasted event: the event store stores it without persoonsgegevens
        IEvent[] events =
        [
            registratie,
            _autoFixture.Create<VertegenwoordigerWerdOvergenomenUitKBO>() with
            {
                VertegenwoordigerId = Eerste,
            },
            _autoFixture.Create<VertegenwoordigerWerdOvergenomenUitKBO>() with
            {
                VertegenwoordigerId = Tweede,
            },
        ];
#pragma warning restore CS0618

        await using var session = fixture.Store.LightweightSession();
        await CreateEventStore(session).SaveNew(registratie.VCode, Metadata, CancellationToken.None, events);

        return registratie.VCode;
    }

    private async Task Append(string vCode, IEvent @event)
    {
        await using var session = fixture.Store.LightweightSession();
        await CreateEventStore(session).Save(vCode, null, Metadata, CancellationToken.None, @event);
    }

    private async Task StartBewaartermijnen(string vCode, Instant vervaldag, string reden)
    {
        await using var session = fixture.Store.LightweightSession();

        await new StartBewaartermijnenVoorVerenigingCommandHandler().Handle(
            new StartBewaartermijnenVoorVerenigingCommand(
                vCode,
                PersoonsgegevensType.Vertegenwoordigers.Value,
                vervaldag,
                reden
            ),
            CreateEventStore(session),
            _notifier.Object,
            NullLogger<StartBewaartermijnenVoorVerenigingCommandHandler>.Instance,
            CancellationToken.None
        );
    }

    private async Task Annuleer(string vCode)
    {
        await using var session = fixture.Store.LightweightSession();

        await new AnnuleerBewaartermijnenVoorVerenigingCommandHandler().Handle(
            new AnnuleerBewaartermijnenVoorVerenigingCommand(vCode),
            CreateEventStore(session),
            NullLogger<AnnuleerBewaartermijnenVoorVerenigingCommandHandler>.Instance,
            CancellationToken.None
        );
    }

    private async Task Verloop(string vCode, int vertegenwoordigerId)
    {
        await using var session = fixture.Store.LightweightSession();

        var handler = new VerloopBewaartermijnCommandHandler(
            new VertegenwoordigerPersoonsgegevensRepository(
                session,
                new VertegenwoordigerPersoonsgegevensQuery(session)
            ),
            session
        );

        await handler.Handle(
            new CommandEnvelope<VerloopBewaartermijnCommand>(
                new VerloopBewaartermijnCommand(vCode, vertegenwoordigerId),
                Metadata
            )
        );
    }

    private async Task<BewaartermijnState?> LoadBewaartermijn(string vCode, int vertegenwoordigerId)
    {
        await using var session = fixture.Store.QuerySession();

        return await session.Events.AggregateStreamAsync<BewaartermijnState>(
            BewaartermijnId.CreateId(VCode.Create(vCode), PersoonsgegevensType.Vertegenwoordigers, vertegenwoordigerId)
        );
    }

    private async Task<bool> HeeftPersoonsgegevens(string vCode, int vertegenwoordigerId)
    {
        await using var session = fixture.Store.QuerySession();

        return await session
            .Query<VertegenwoordigerPersoonsgegevensDocument>()
            .AnyAsync(x => x.VCode == vCode && x.VertegenwoordigerId == vertegenwoordigerId);
    }

    private async Task<bool> IsGeanonimiseerd(string vCode, int vertegenwoordigerId) =>
        await CountGeanonimiseerd(vCode, vertegenwoordigerId) > 0;

    private async Task<int> CountGeanonimiseerd(string vCode, int vertegenwoordigerId)
    {
        await using var session = fixture.Store.QuerySession();
        var events = await session.Events.FetchStreamAsync(vCode);

        return events
            .Select(e => e.Data)
            .OfType<VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd>()
            .Count(e => e.VertegenwoordigerId == vertegenwoordigerId);
    }

    private static CommandMetadata Metadata => CommandMetadata.ForDigitaalVlaanderenProcess;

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
