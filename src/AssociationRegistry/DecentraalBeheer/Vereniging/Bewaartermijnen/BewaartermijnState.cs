namespace AssociationRegistry.DecentraalBeheer.Vereniging.Bewaartermijnen;

using Events;
using Framework;
using JasperFx;
using NodaTime;

/// <summary>
///     The state of a bewaartermijn, built from its own stream (the <see cref="BewaartermijnId" />): one per
///     vertegenwoordiger of a vereniging.
/// </summary>
public record BewaartermijnState : IHasVersion
{
    /// <summary>The stream key: Marten needs an identity to aggregate the stream. The same as the BewaartermijnId.</summary>
    [Identity]
    public string Id { get; set; } = null!;

    /// <summary>Set by Marten: the version of the stream, for optimistic concurrency.</summary>
    public long Version { get; set; }

    public string VCode { get; init; } = null!;
    public string PersoonsgegevensType { get; init; } = null!;
    public int EntityId { get; init; }
    public string Reden { get; init; } = null!;
    public Instant Vervaldag { get; init; }

    public BewaartermijnStatus Status { get; init; } = null!;

    public bool IsGepland => Status == BewaartermijnStatus.Gepland;

    /// <summary>Gepland and the vervaldag is over: the job of the scheduled host lets it verlopen or annuleert it.</summary>
    public bool IsVerstrekenOp(Instant now) => IsGepland && Vervaldag < now;

    /// <summary>
    ///     Only a geannuleerde bewaartermijn starts again. A geplande keeps running with its first vervaldag, and after a
    ///     verlopen one the persoonsgegevens are already gone.
    /// </summary>
    public bool KanHerstarten => Status == BewaartermijnStatus.Geannuleerd;

    /// <summary>Only for a <see cref="IsGepland">geplande</see> bewaartermijn. The caller deletes the persoonsgegevens.</summary>
    public BewaartermijnWerdVerlopen Verloop()
    {
        ThrowIfNotGepland();

        return new BewaartermijnWerdVerlopen(Id, VCode, PersoonsgegevensType, EntityId, Reden, Vervaldag);
    }

    /// <summary>Only for a <see cref="IsGepland">geplande</see> bewaartermijn. Nothing is deleted.</summary>
    public BewaartermijnWerdGeannuleerd Annuleer(string reden)
    {
        ThrowIfNotGepland();

        return new BewaartermijnWerdGeannuleerd(Id, VCode, PersoonsgegevensType, EntityId, reden);
    }

    /// <summary>Only when it <see cref="KanHerstarten" />: Gepland again, with the new vervaldag and reden.</summary>
    public BewaartermijnWerdGestartV2 Herstart(Instant vervaldag, string reden)
    {
        if (!KanHerstarten)
            throw new InvalidOperationException($"Bewaartermijn {Id} is {Status}: only a geannuleerde starts again.");

        return new BewaartermijnWerdGestartV2(Id, VCode, PersoonsgegevensType, EntityId, vervaldag, reden);
    }

    private void ThrowIfNotGepland()
    {
        if (!IsGepland)
            throw new InvalidOperationException($"Bewaartermijn {Id} is {Status}, not {BewaartermijnStatus.Gepland}.");
    }

    public BewaartermijnState Apply(BewaartermijnWerdGestartV2 @event) =>
        this with
        {
            Id = @event.BewaartermijnId,
            VCode = @event.VCode,
            PersoonsgegevensType = @event.PersoonsgegevensType,
            EntityId = @event.EntityId,
            Reden = @event.Reden,
            Vervaldag = @event.Vervaldag,
            Status = BewaartermijnStatus.Gepland,
        };

    public BewaartermijnState Apply(BewaartermijnWerdVerlopen _) => this with { Status = BewaartermijnStatus.Verlopen };

    public BewaartermijnState Apply(BewaartermijnWerdGeannuleerd _) =>
        this with
        {
            Status = BewaartermijnStatus.Geannuleerd,
        };
}
