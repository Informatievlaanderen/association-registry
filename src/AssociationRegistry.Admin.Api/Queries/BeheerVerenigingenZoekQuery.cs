namespace AssociationRegistry.Admin.Api.Queries;

using System.Text.RegularExpressions;
using DecentraalBeheer.Vereniging;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Mapping;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Framework;
using Hosts.Configuration.ConfigurationBindings;
using Schema.Search;
using Vereniging;
using WebApi.Verenigingen.Search;
using WebApi.Verenigingen.Search.RequestModels;

public interface IBeheerVerenigingenZoekQuery
    : IQuery<SearchResponse<VerenigingZoekDocument>, BeheerVerenigingenZoekFilter>;

public class BeheerVerenigingenZoekQuery : IBeheerVerenigingenZoekQuery
{
    private readonly ElasticsearchClient _client;
    private readonly TypeMapping _typeMapping;
    private readonly ElasticSearchOptionsSection _elasticSearchOptionsSection;

    public BeheerVerenigingenZoekQuery(
        ElasticsearchClient client,
        TypeMapping typeMapping,
        ElasticSearchOptionsSection elasticSearchOptionsSection
    )
    {
        _client = client;
        _typeMapping = typeMapping;
        _elasticSearchOptionsSection = elasticSearchOptionsSection;
    }

    public async Task<SearchResponse<VerenigingZoekDocument>> ExecuteAsync(
        BeheerVerenigingenZoekFilter filter,
        CancellationToken cancellationToken
    )
    {
        var sort = SearchVerenigingenExtensions.ParseSort(
            filter.Sort,
            new List<SortOptions>
            {
                new()
                {
                    Field = new FieldSort { Field = FieldTerms.VCode, Order = SortOrder.Desc },
                },
            },
            _typeMapping
        );

        var searchRequest = new SearchRequest<VerenigingZoekDocument>(
            _elasticSearchOptionsSection.Indices!.Verenigingen!
        )
        {
            From = filter.PaginationQueryParams.Offset,
            Size = filter.PaginationQueryParams.Limit,
            Sort = sort,
            Query = BuildQuery(filter),
            TrackTotalHits = true,
        };

        return await _client.SearchAsync<VerenigingZoekDocument>(searchRequest, cancellationToken);
    }

    internal static Query BuildQuery(BeheerVerenigingenZoekFilter filter) =>
        new BoolQuery
        {
            Filter = filter.Namens is { } namens ? new List<Query> { ZichtbaarVoor(namens) } : null,
            Must = new List<Query> { new QueryStringQuery { Query = filter.Query } },
            MustNot = new List<Query>
            {
                new TermQuery { Field = FieldTerms.IsVerwijderd, Value = true },
                new TermQuery { Field = FieldTerms.IsDubbel, Value = true },
            },
        };

    /// <summary>
    ///     What vr-namens finds: itself, and as koepel its leden with an actief lidmaatschap and its subverenigingen,
    ///     except gestopte. Checked on the document itself, not on a list of vCodes from another projection: the relatie
    ///     and the data come from the same moment, so a koepel never finds data from after its relatie ended.
    /// </summary>
    private static Query ZichtbaarVoor(NamensZoekfilter namens)
    {
        var zichtbaar = new List<Query>
        {
            new TermQuery { Field = FieldTerms.VCode, Value = namens.VCode },
        };

        if (namens.AlsKoepel)
            zichtbaar.Add(LidOfSubverenigingVan(namens.VCode));

        return new BoolQuery { Should = zichtbaar, MinimumShouldMatch = 1 };
    }

    // The status of the lidmaatschap, not its datums: the job of the scheduled host keeps it up to date.
    private static Query LidOfSubverenigingVan(string koepel) =>
        new BoolQuery
        {
            Should = new List<Query>
            {
                new NestedQuery
                {
                    Path = FieldTerms.Lidmaatschappen,
                    Query = new BoolQuery
                    {
                        Filter = new List<Query>
                        {
                            new TermQuery { Field = FieldTerms.LidmaatschapAndereVereniging, Value = koepel },
                            // Match, not term: an index created before the status got its keyword mapping
                            // (2026-12-07) has it as text from dynamic mapping ("actief"), where a term never matches.
                            // On a keyword field a match is the same exact comparison.
                            new MatchQuery
                            {
                                Field = FieldTerms.LidmaatschapStatus,
                                Query = LidmaatschapStatus.Actief.Value,
                            },
                        },
                    },
                },
                new TermQuery { Field = FieldTerms.SubverenigingVanAndereVereniging, Value = koepel },
            },
            MinimumShouldMatch = 1,
            // Verwijderd and dubbel: never found, see BuildQuery. Gestopt only here: without vr-namens it is found.
            MustNot = new List<Query>
            {
                new TermQuery { Field = FieldTerms.Status, Value = Schema.Constants.VerenigingStatus.Gestopt },
            },
        };
}

/// <summary>Who searches with vr-namens.</summary>
/// <param name="VCode">The vereniging from vr-namens.</param>
/// <param name="AlsKoepel">
///     It can act as koepel (<see cref="DecentraalBeheer.Vereniging.Koepels.NamensMachtiging.KanHandelenAlsKoepel" />):
///     it also finds its leden and subverenigingen.
/// </param>
public record NamensZoekfilter(string VCode, bool AlsKoepel);

public record BeheerVerenigingenZoekFilter
{
    public static readonly string ExpandedVerenigingsType =
        $"(verenigingstype.code:{Verenigingstype.VZER.Code} OR verenigingstype.code:{Verenigingstype.FeitelijkeVereniging.Code})";
    public string Query { get; }
    public string? Sort { get; }
    public PaginationQueryParams PaginationQueryParams { get; }

    /// <summary>Only what vr-namens may find. <c>null</c>: every vereniging (a beheerder).</summary>
    public NamensZoekfilter? Namens { get; init; }

    public BeheerVerenigingenZoekFilter(string query, string? sort, PaginationQueryParams paginationQueryParams)
    {
        Query = ExpandVerenigingsTypeForVzerMigration(query);
        Sort = sort;
        PaginationQueryParams = paginationQueryParams;
    }

    static BeheerVerenigingenZoekFilter() { }

    private static string ExpandVerenigingsTypeForVzerMigration(string query)
    {
        var replacement = ExpandedVerenigingsType;

        var pattern =
            $@"\bverenigingstype.code\s*:\s*({Verenigingstype.VZER.Code}|{Verenigingstype.FeitelijkeVereniging.Code})\b"; // Capture any value after type:

        return Regex.Replace(query, pattern, replacement, RegexOptions.IgnoreCase);
    }
}
