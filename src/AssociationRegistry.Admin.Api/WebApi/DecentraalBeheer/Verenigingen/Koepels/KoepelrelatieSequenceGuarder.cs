namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Koepels;

using AssociationRegistry.Admin.Schema.Koepelrelaties;
using Marten;
using ProjectionHost.Projections.Koepelrelaties;
using SequenceGuarding;

public class KoepelrelatieSequenceGuarder : SequenceGuarder<KoepelgegevensDocument>
{
    public KoepelrelatieSequenceGuarder(IDocumentStore documentStore)
        : base(documentStore, ValidationMessages.Status412Koepelrelaties, KoepelrelatieProjection.ShardName) { }
}
