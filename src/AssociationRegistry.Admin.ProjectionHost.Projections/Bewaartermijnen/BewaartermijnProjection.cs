namespace AssociationRegistry.Admin.ProjectionHost.Projections.Bewaartermijnen;

using AssociationRegistry.Admin.Schema.Bewaartermijn;
using AssociationRegistry.Events;
using AssociationRegistry.Framework;
using JasperFx.Events;
using JasperFx.Events.Projections;
using Marten.Events.Aggregation;

public partial class BewaartermijnProjection : SingleStreamProjection<BewaartermijnDocument, string>
{
    public static readonly ShardName ShardName = new("beheer.postgres.bewaartermijn");

    public BewaartermijnProjection()
    {
        Name = ShardName.Name;
    }

    public BewaartermijnDocument Create(IEvent<BewaartermijnWerdGestartV2> @event)
    {
        var tijdstip = @event.GetHeaderInstant(MetadataHeaderNames.Tijdstip);

        return new BewaartermijnDocument(
            @event.Data.BewaartermijnId,
            @event.Data.VCode,
            @event.Data.PersoonsgegevensType,
            @event.Data.EntityId,
            @event.Data.Reden,
            BewaartermijnStatus.StatusGepland.Naam,
            @event.Data.Vervaldag,
            [new BewaartermijnGebeurtenis(BewaartermijnStatus.StatusGepland.Naam, tijdstip)]
        );
    }

    /// <summary>A geannuleerde bewaartermijn that starts again: Gepland, with the new vervaldag and reden.</summary>
    public BewaartermijnDocument Apply(BewaartermijnDocument doc, IEvent<BewaartermijnWerdGestartV2> @event) =>
        WithStatus(doc, BewaartermijnStatus.StatusGepland.Naam, @event) with
        {
            Reden = @event.Data.Reden,
            Vervaldag = @event.Data.Vervaldag,
        };

    public BewaartermijnDocument Apply(BewaartermijnDocument doc, IEvent<BewaartermijnWerdVerlopen> @event) =>
        WithStatus(doc, BewaartermijnStatus.StatusVerlopen.Naam, @event);

    public BewaartermijnDocument Apply(BewaartermijnDocument doc, IEvent<BewaartermijnWerdGeannuleerd> @event) =>
        WithStatus(doc, BewaartermijnStatus.StatusGeannuleerd.Naam, @event);

    private static BewaartermijnDocument WithStatus(
        BewaartermijnDocument doc,
        string status,
        JasperFx.Events.IEvent @event
    )
    {
        var tijdstip = @event.GetHeaderInstant(MetadataHeaderNames.Tijdstip);

        return doc with
        {
            Status = status,
            Gebeurtenissen = doc.Gebeurtenissen.Append(new BewaartermijnGebeurtenis(status, tijdstip)).ToArray(),
        };
    }
}
