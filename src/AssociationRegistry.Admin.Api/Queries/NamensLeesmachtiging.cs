namespace AssociationRegistry.Admin.Api.Queries;

using System.Diagnostics.CodeAnalysis;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Koepels;
using DecentraalBeheer.Vereniging.Koepels.Exceptions;
using Framework;
using Marten;

/// <summary>
///     What the vereniging from vr-namens may read: the same rules as for writing. vr-namens may read a vereniging when
///     it is that vereniging, or its koepel: identified as koepel, with an accepted privacyverklaring, not gestopt, and
///     the vereniging is its actief lid or its subvereniging. Without vr-namens nothing is checked: a beheerder reads.
/// </summary>
public interface INamensLeesmachtiging
{
    /// <summary>
    ///     Throws <see cref="NamensIsNietGemachtigdVoorVereniging" /> (a 403) when namens may not read the vereniging.
    ///     Checked on the event store, like <see cref="NamensMachtiging" /> for writing, not on a projection: a relatie
    ///     that just ended no longer gives access, even when the projections lag behind. The status of the vereniging
    ///     does not matter: a koepel still reads its gestopte or dubbele lid.
    /// </summary>
    /// <param name="vCode">The vCode as the document of the vereniging has it.</param>
    Task ThrowIfNietGemachtigd(VCode? namens, string vCode, CancellationToken cancellationToken);

    /// <summary>
    ///     What namens finds with zoeken. Whether it can act as koepel comes from the event store; which verenigingen are
    ///     its leden and subverenigingen is checked on the search documents themselves (see
    ///     <see cref="BeheerVerenigingenZoekQuery" />).
    /// </summary>
    Task<NamensZoekfilter> Zoekfilter(VCode namens, CancellationToken cancellationToken);
}

public class NamensLeesmachtiging : INamensLeesmachtiging
{
    private readonly IDocumentStore _documentStore;
    private readonly IClock _clock;

    public NamensLeesmachtiging(IDocumentStore documentStore, IClock clock)
    {
        _documentStore = documentStore;
        _clock = clock;
    }

    public async Task ThrowIfNietGemachtigd(VCode? namens, string vCode, CancellationToken cancellationToken)
    {
        if (namens is null || IsDezelfdeVereniging(namens, vCode))
            return;

        await using var session = _documentStore.QuerySession();

        var koepel = await LoadNamens(session, namens, cancellationToken);

        if (!KanHandelen(koepel))
            throw new NamensIsNietGemachtigdVoorVereniging();

        // The lidmaatschappen and the subvereniging are kept by the vereniging, not by its koepel.
        var vereniging =
            await session.Events.AggregateStreamAsync<VerenigingState>(vCode, token: cancellationToken)
            ?? throw new NamensIsNietGemachtigdVoorVereniging();

        NamensMachtiging.Create(koepel, vereniging, _clock.Today);
    }

    public async Task<NamensZoekfilter> Zoekfilter(VCode namens, CancellationToken cancellationToken)
    {
        await using var session = _documentStore.QuerySession();

        var koepel = await LoadNamens(session, namens, cancellationToken);

        return new NamensZoekfilter(namens.Value, KanHandelen(koepel) && NamensMachtiging.KanHandelenAlsKoepel(koepel));
    }

    /// <summary>
    ///     Like <c>NamensMachtigingMiddleware.LoadNamens</c> on the write side, which cannot load it: an unknown,
    ///     verwijderde or dubbele vereniging cannot act. A gestopte can act for itself. <see cref="NamensMachtiging" />
    ///     checks the koepelstatus, the privacyverklaring and that a koepel is not gestopt.
    /// </summary>
    public static bool KanHandelen([NotNullWhen(true)] VerenigingState? namens) =>
        namens is not null && !namens.IsVerwijderd && namens.VerenigingStatus is not VerenigingStatus.StatusDubbel;

    private static Task<VerenigingState?> LoadNamens(
        IQuerySession session,
        VCode namens,
        CancellationToken cancellationToken
    ) => session.Events.AggregateStreamAsync<VerenigingState>(namens.Value, token: cancellationToken);

    private static bool IsDezelfdeVereniging(VCode namens, string vCode) =>
        string.Equals(namens.Value, vCode, StringComparison.InvariantCultureIgnoreCase);
}
