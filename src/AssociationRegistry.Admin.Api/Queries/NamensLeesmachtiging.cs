namespace AssociationRegistry.Admin.Api.Queries;

using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Koepels;
using DecentraalBeheer.Vereniging.Koepels.Exceptions;
using Framework;
using Marten;
using ProjectionHost.Projections.Koepelrelaties;
using Schema.Koepelrelaties;
using WebApi.Verenigingen.SequenceGuarding;
using VerenigingStatus = Schema.Constants.VerenigingStatus;

/// <summary>
///     What the vereniging from vr-namens may read: the same rules as <see cref="NamensMachtiging" /> for writing, on
///     the koepelrelatie projection instead of the aggregates. vr-namens may read a vereniging when it is that
///     vereniging, or its koepel: identified as koepel, with an accepted privacyverklaring, and the vereniging is its
///     actief lid or its subvereniging (<see cref="KoepelrelatieDocument.IsActiefOp" />). The status of the vereniging
///     does not matter: a koepel still reads its gestopte or dubbele lid. Without vr-namens nothing is checked: a
///     beheerder reads.
/// </summary>
public interface INamensLeesmachtiging
{
    /// <summary>Throws <see cref="NamensIsNietGemachtigdVoorVereniging" /> (a 403) when namens may not read the vereniging.</summary>
    /// <param name="vCode">The vCode as the document of the vereniging has it.</param>
    /// <param name="expectedSequence">
    ///     The sequence of the event store, the same for every projection: also waited for on the koepelrelatie
    ///     projection, so a relatie that was just added or ended counts.
    /// </param>
    Task ThrowIfNietGemachtigd(
        VCode? namens,
        string vCode,
        long? expectedSequence,
        CancellationToken cancellationToken
    );

    /// <summary>The vCodes namens may read: itself, and as koepel its actieve leden and its subverenigingen.</summary>
    Task<string[]> ZichtbareVCodes(VCode namens, CancellationToken cancellationToken);
}

public class NamensLeesmachtiging : INamensLeesmachtiging
{
    private readonly IDocumentStore _documentStore;
    private readonly NamensLeesmachtigingSequenceGuarder _sequenceGuarder;
    private readonly IClock _clock;

    public NamensLeesmachtiging(
        IDocumentStore documentStore,
        NamensLeesmachtigingSequenceGuarder sequenceGuarder,
        IClock clock
    )
    {
        _documentStore = documentStore;
        _sequenceGuarder = sequenceGuarder;
        _clock = clock;
    }

    public async Task ThrowIfNietGemachtigd(
        VCode? namens,
        string vCode,
        long? expectedSequence,
        CancellationToken cancellationToken
    )
    {
        if (namens is null || IsDezelfdeVereniging(namens, vCode))
            return;

        await _sequenceGuarder.ThrowIfSequenceNotReached(expectedSequence);

        await using var session = _documentStore.QuerySession();

        var koepel = await session.LoadAsync<KoepelgegevensDocument>(namens.Value, cancellationToken);

        if (!KanHandelenAlsKoepel(koepel))
            throw new NamensIsNietGemachtigdVoorVereniging();

        var heeftActiefLidOfSub = await session
            .Query<KoepelrelatieDocument>()
            .Where(x => x.KoepelVCode == namens.Value && x.VCode == vCode)
            .Where(KoepelrelatieDocument.IsActiefOp(_clock.Today))
            .AnyAsync(cancellationToken);

        if (!heeftActiefLidOfSub)
            throw new NamensIsNietGemachtigdVoorVereniging();
    }

    public async Task<string[]> ZichtbareVCodes(VCode namens, CancellationToken cancellationToken)
    {
        await using var session = _documentStore.QuerySession();

        var koepel = await session.LoadAsync<KoepelgegevensDocument>(namens.Value, cancellationToken);

        if (!KanHandelenAlsKoepel(koepel))
            return [namens.Value];

        var ledenEnSubs = await session
            .Query<KoepelrelatieDocument>()
            .Where(x => x.KoepelVCode == namens.Value)
            .Where(KoepelrelatieDocument.IsActiefOp(_clock.Today))
            .Select(x => x.VCode)
            .ToListAsync(cancellationToken);

        // The domain does not let a vereniging be both lid and subvereniging of a koepel.
        return ledenEnSubs.Prepend(namens.Value).ToArray();
    }

    /// <summary>
    ///     Like <see cref="NamensMachtiging" />: identified as koepel, with an accepted privacyverklaring. And like the
    ///     write side, which cannot load it, an unknown, verwijderde (no document) or dubbele koepel cannot act. A
    ///     gestopte koepel can.
    /// </summary>
    public static bool KanHandelenAlsKoepel(KoepelgegevensDocument? koepel) =>
        koepel is not null
        && koepel.Status != VerenigingStatus.Dubbel
        && Koepelstatus.Parse(koepel.Koepelstatus).IsKoepel
        && koepel.PrivacyVerklaringGeaccepteerd;

    private static bool IsDezelfdeVereniging(VCode namens, string vCode) =>
        string.Equals(namens.Value, vCode, StringComparison.InvariantCultureIgnoreCase);
}

/// <summary>
///     Waits for the koepelrelatie projection before checking vr-namens. Its own message: the detail or historiek did
///     reach the sequence, the relaties of vr-namens did not yet.
/// </summary>
public class NamensLeesmachtigingSequenceGuarder : SequenceGuarder<KoepelgegevensDocument>
{
    public NamensLeesmachtigingSequenceGuarder(IDocumentStore documentStore)
        : base(documentStore, ValidationMessages.Status412NamensLeesmachtiging, KoepelrelatieProjection.ShardName) { }
}
