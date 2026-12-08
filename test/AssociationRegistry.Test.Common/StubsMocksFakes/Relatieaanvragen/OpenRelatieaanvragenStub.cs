namespace AssociationRegistry.Test.Common.StubsMocksFakes.Relatieaanvragen;

using AssociationRegistry.DecentraalBeheer.Relatieaanvragen;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.Events;
using AssociationRegistry.EventStore;
using AssociationRegistry.Framework;

/// <summary>
///     The open relatieaanvragen of a vereniging, for a handler that only reads them: lidmaatschappen and subtype check
///     them before they make a relatie directly.
/// </summary>
public class OpenRelatieaanvragenStub : IRelatieaanvraagRepository
{
    private readonly OpenRelatieaanvragen _openRelatieaanvragen;

    public OpenRelatieaanvragenStub(OpenRelatieaanvragen? openRelatieaanvragen = null)
    {
        _openRelatieaanvragen = openRelatieaanvragen ?? OpenRelatieaanvragen.Geen;
    }

    /// <summary>The koepel and vereniging of each request, in order.</summary>
    public List<(VCode Koepel, VCode Vereniging)> Requested { get; } = [];

    public Task<OpenRelatieaanvragen> GetOpenRelatieaanvragen(
        VCode koepelVCode,
        VCode verenigingVCode,
        CancellationToken cancellationToken
    )
    {
        Requested.Add((koepelVCode, verenigingVCode));

        return Task.FromResult(_openRelatieaanvragen);
    }

    public Task<StreamActionResult> SaveNew(
        Relatieaanvraag relatieaanvraag,
        CommandMetadata metadata,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();

    public Task<RelatieaanvraagState> Load(RelatieaanvraagId aanvraagId, long? expectedVersion) =>
        throw new NotSupportedException();

    public Task<StreamActionResult> SaveBevestiging(
        RelatieaanvraagState relatieaanvraag,
        RelatieaanvraagWerdBevestigd bevestigd,
        VerenigingsBase vereniging,
        CommandMetadata metadata,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();

    public Task<StreamActionResult> SaveAfsluiting(
        RelatieaanvraagState relatieaanvraag,
        IRelatieaanvraagEvent afsluiting,
        CommandMetadata metadata,
        CancellationToken cancellationToken
    ) => throw new NotSupportedException();
}
