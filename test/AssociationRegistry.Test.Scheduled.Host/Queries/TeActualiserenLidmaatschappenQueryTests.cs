namespace AssociationRegistry.Test.Scheduled.Host.Queries;

using Admin.Schema.Lidmaatschappen;
using AssociationRegistry.Scheduled.Host.Queries;
using AssociationRegistry.Test.Common.Framework;
using AssociationRegistry.Test.Common.StubsMocksFakes.Clocks;
using DecentraalBeheer.Vereniging;
using FluentAssertions;
using Marten;

public class TeActualiserenLidmaatschappenQueryTests
{
    private static readonly DateOnly Today = new(2026, 12, 3);

    [Fact]
    public async ValueTask Returns_Only_The_Lidmaatschappen_Whose_Status_Changes_Today()
    {
        var store = await TestDocumentStoreFactory.CreateAsync(nameof(TeActualiserenLidmaatschappenQueryTests));
        var session = store.LightweightSession();

        session.StoreObjects([
            // Gepland: actief from the van-datum.
            Document(1, LidmaatschapStatus.Gepland, van: Today, tot: null),
            Document(2, LidmaatschapStatus.Gepland, van: Today.AddDays(-3), tot: Today.AddDays(30)),
            Document(3, LidmaatschapStatus.Gepland, van: Today.AddDays(1), tot: null),
            // Actief: verlopen the day after the tot-datum.
            Document(4, LidmaatschapStatus.Actief, van: null, tot: Today.AddDays(-1)),
            Document(5, LidmaatschapStatus.Actief, van: Today.AddDays(-30), tot: Today),
            Document(6, LidmaatschapStatus.Actief, van: null, tot: null),
            // Verlopen stays verlopen.
            Document(7, LidmaatschapStatus.Verlopen, van: Today.AddDays(-30), tot: Today.AddDays(-10)),
        ]);

        await session.SaveChangesAsync();

        var sut = new TeActualiserenLidmaatschappenQuery(session, new ClockStub(Today));
        var actual = await sut.ExecuteAsync(CancellationToken.None);

        actual.Select(lidmaatschap => lidmaatschap.LidmaatschapId).Should().BeEquivalentTo([1, 2, 4]);
    }

    private static LidmaatschapDocument Document(
        int lidmaatschapId,
        LidmaatschapStatus status,
        DateOnly? van,
        DateOnly? tot
    ) =>
        new()
        {
            Id = LidmaatschapDocument.CreateId("V0001001", lidmaatschapId),
            VCode = "V0001001",
            LidmaatschapId = lidmaatschapId,
            Status = status.Value,
            Van = van,
            Tot = tot,
        };
}
