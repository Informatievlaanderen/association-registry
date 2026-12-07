namespace AssociationRegistry.Scheduled.Host.Queries;

using Admin.Schema.Lidmaatschappen;
using DecentraalBeheer.Vereniging;
using Framework;
using Marten;

public interface ITeActualiserenLidmaatschappenQuery : IQuery<IReadOnlyList<LidmaatschapDocument>>;

/// <summary>
///     Reads the projection: the lidmaatschappen whose status changes today, as <see cref="LidmaatschapStatus.Bepaal" />
///     decides it. A Gepland lidmaatschap whose van-datum came, an Actief one whose tot-datum has passed. When the
///     projection is behind, a lidmaatschap is found a day later: the handler decides on the stream.
/// </summary>
public class TeActualiserenLidmaatschappenQuery : ITeActualiserenLidmaatschappenQuery
{
    private readonly IDocumentSession _session;
    private readonly IClock _clock;

    public TeActualiserenLidmaatschappenQuery(IDocumentSession session, IClock clock)
    {
        _session = session;
        _clock = clock;
    }

    public async Task<IReadOnlyList<LidmaatschapDocument>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var gepland = LidmaatschapStatus.Gepland.Value;
        var actief = LidmaatschapStatus.Actief.Value;
        var today = _clock.Today;

        return await _session
            .Query<LidmaatschapDocument>()
            // A null datum never matches: without van-datum it is not gepland, without tot-datum it never expires.
            .Where(lidmaatschap =>
                (lidmaatschap.Status == gepland && lidmaatschap.Van <= today)
                || (lidmaatschap.Status == actief && lidmaatschap.Tot < today)
            )
            .ToListAsync(token: cancellationToken);
    }
}
