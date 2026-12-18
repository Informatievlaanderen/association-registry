namespace AssociationRegistry.Test.Admin.Api.Queries.BeheerVerenigingZoekQuery.BeheerVerenigingenZoekFilterTests;

using AssociationRegistry.Admin.Api.Queries;
using AssociationRegistry.Admin.Api.WebApi.Verenigingen.Search.RequestModels;
using AssociationRegistry.Admin.Schema.Search;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using Elastic.Clients.Elasticsearch;
using Elastic.Transport.Extensions;
using FluentAssertions;
using Xunit;
using SchemaStatus = AssociationRegistry.Admin.Schema.Constants.VerenigingStatus;

/// <summary>
///     With vr-namens the query itself limits the results, on the search document: itself, and as koepel its leden with
///     an actief lidmaatschap and its subverenigingen, without gestopte. The real search is in the Postman scenarios
///     (namens-machtiging, Beheer zoeken).
/// </summary>
public class When_Searching_With_Namens
{
    private const string Namens = "V0001001";

    private static readonly ElasticsearchClient Client = new(
        new ElasticsearchClientSettings(new Uri("http://localhost:9200"))
    );

    private static string Query(NamensZoekfilter? namens) =>
        Client.RequestResponseSerializer.SerializeToString(
            BeheerVerenigingenZoekQuery.BuildQuery(
                new BeheerVerenigingenZoekFilter("*", null, new PaginationQueryParams()) { Namens = namens }
            )
        );

    [Fact]
    public void Without_Namens_Then_Nothing_Is_Limited() => Query(null).Should().NotContain(Namens);

    [Fact]
    public void Not_As_Koepel_Then_Only_Itself()
    {
        var query = Query(new NamensZoekfilter(Namens, AlsKoepel: false));

        query.Should().Contain($"\"{FieldTerms.VCode}\"").And.Contain(Namens);
        query
            .Should()
            .NotContain(FieldTerms.Lidmaatschappen)
            .And.NotContain(FieldTerms.SubverenigingVanAndereVereniging);
    }

    [Fact]
    public void As_Koepel_Then_Also_Its_Actieve_Leden_And_Subverenigingen_Without_Gestopte()
    {
        var query = Query(new NamensZoekfilter(Namens, AlsKoepel: true));

        query.Should().Contain("\"nested\"").And.Contain($"\"path\":\"{FieldTerms.Lidmaatschappen}\"");
        query.Should().Contain(FieldTerms.LidmaatschapAndereVereniging);
        query.Should().Contain(FieldTerms.LidmaatschapStatus).And.Contain($"\"{LidmaatschapStatus.Actief.Value}\"");
        query.Should().Contain(FieldTerms.SubverenigingVanAndereVereniging);
        query.Should().Contain($"\"{SchemaStatus.Gestopt}\"");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Then_Verwijderde_And_Dubbele_Are_Never_Found(bool alsKoepel)
    {
        var query = Query(new NamensZoekfilter(Namens, alsKoepel));

        query.Should().Contain("\"must_not\"");
        query.Should().Contain($"\"{FieldTerms.IsVerwijderd}\"").And.Contain($"\"{FieldTerms.IsDubbel}\"");
    }
}
