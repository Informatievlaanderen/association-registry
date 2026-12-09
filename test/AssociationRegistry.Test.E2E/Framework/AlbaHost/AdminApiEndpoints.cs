namespace AssociationRegistry.Test.E2E.Framework.AlbaHost;

using System.Net;
using System.Net.Http.Json;
using System.Web;
using Admin.Api;
using Admin.Api.Infrastructure;
using Admin.Api.WebApi.Administratie.Bewaartermijnen;
using Admin.Api.WebApi.Administratie.Configuratie;
using Admin.Api.WebApi.Administratie.Sync.ResponseModels;
using Admin.Api.WebApi.Relatieaanvragen.Opvragen.ResponseModels;
using Admin.Api.WebApi.Verenigingen.Detail.ResponseModels;
using Admin.Api.WebApi.Verenigingen.Historiek.ResponseModels;
using Admin.Api.WebApi.Verenigingen.Koepels.ResponseModels;
using Admin.Api.WebApi.Verenigingen.Search.ResponseModels;
using Admin.ProjectionHost.Projections.Search.Zoeken;
using Alba;
using Be.Vlaanderen.Basisregisters.BasicApiProblem;
using Elastic.Clients.Elasticsearch;
using FluentAssertions;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ITestOutputHelper = Xunit.ITestOutputHelper;

public static class AdminApiEndpoints
{
    public static async Task<HistoriekResponse> GetBeheerHistoriek(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string vCode,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryAsync<HistoriekResponse>($"/v1/verenigingen/{vCode}/historiek");

    public static async Task<KboSyncHistoriekResponse> GetKboSyncHistoriek(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string vCode,
        ITestOutputHelper? outputHelper = null,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryUntilAsync<KboSyncHistoriekResponse>(
                $"/v1/verenigingen/kbo/historiek",
                deSerializedResponseMeetsCriteria: response => response.Any(x => x.VCode == vCode),
                outputHelper: outputHelper
            );

    public static async Task<DetailVerenigingResponse> GetBeheerDetail(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string vCode,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryAsync<DetailVerenigingResponse>($"/v1/verenigingen/{vCode}");

    public static async Task<KoepelgegevensResponse> GetKoepelgegevens(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string vCode,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryAsync<KoepelgegevensResponse>($"/v1/verenigingen/{vCode}/koepelgegevens");

    public static async Task<RelatieaanvraagResponse> GetRelatieaanvraag(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string aanvraagId,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryAsync<RelatieaanvraagResponse>($"/v1/relatieaanvragen/{aanvraagId}");

    public static async Task<RelatieaanvragenResponse> GetRelatieaanvragen(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string vCode,
        string? status = null,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryAsync<RelatieaanvragenResponse>(
                status is null
                    ? $"/v1/verenigingen/{vCode}/relatieaanvragen"
                    : $"/v1/verenigingen/{vCode}/relatieaanvragen?status={status}"
            );

    public static async Task<BewaartermijnResponse> GetBewaartermijn(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string vCode,
        int vertegenwoordigerId,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryAsync<BewaartermijnResponse>($"/v1/admin/bewaartermijnen/{vCode}/{vertegenwoordigerId}");

    public static async Task<ProblemDetails> GetProblemDetailsForBeheerDetailHttpResponse(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string vCode,
        long expectedSequence,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryUntilAsync<ProblemDetails>(
                $"/v1/verenigingen/{vCode}?expectedSequence={expectedSequence}",
                responseMeetsCriteria: message => message.StatusCode != HttpStatusCode.PreconditionFailed
            );

    public static async Task<MinimumScoreDuplicateDetectionOverrideResponse> GetMinimumScoreDuplicateDetectionOverride(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        RequestParameters? headers = null
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient, headers)
            .GetWithRetryAsync<MinimumScoreDuplicateDetectionOverrideResponse>(
                "/v1/admin/config/minimumScoreDuplicateDetection"
            );

    public static async Task<HttpResponseMessage> PostMinimumScoreDuplicateDetectionOverride(
        this IAlbaHost source,
        OverrideMinimumScoreDuplicateDetectionRequest request,
        HttpClient authenticatedClient
    ) =>
        await SmartHttpClient
            .Create(source, authenticatedClient)
            .PostAsync("/v1/admin/config/minimumScoreDuplicateDetection", JsonContent.Create(request));

    public static async Task<SearchVerenigingenResponse> GetBeheerZoeken(
        this IAlbaHost source,
        HttpClient authenticatedClient,
        string query,
        IDocumentStore store,
        string? sort = "",
        RequestParameters? headers = null,
        ITestOutputHelper? testOutputHelper = null
    )
    {
        var store2 = source.Services.GetRequiredService<IDocumentStore>();
        var logger = source.Services.GetRequiredService<ILogger<Program>>();
        await source.Services.GetRequiredService<ElasticsearchClient>().Indices.RefreshAsync(Indices.All);

        var allProjectionProgress = await store2.Advanced.AllProjectionProgress();
        logger.LogInformation("all shards{0}", allProjectionProgress);
        logger.LogInformation("beheer shard{0}", BeheerZoekProjectionHandler.ShardName.Identity);

        var result = allProjectionProgress
            .SingleOrDefault(x => x.ShardName == BeheerZoekProjectionHandler.ShardName.Identity)
            ?.Sequence;

        var expectedSequence = headers?.Build().ExpectedSequence;

        bool reachedSequence = result >= expectedSequence;
        var counter = 0;

        while ((!result.HasValue || !reachedSequence) && counter < 200)
        {
            var message =
                $"<<<<<<<<<<<<<<Did not reach the expected sequence yet. Expected: {expectedSequence}, Actual: {result} >>>>>>>>>>>>>{query}";
            logger.LogCritical(message);
            testOutputHelper?.WriteLine(message);

            counter++;
            await Task.Delay(1000 + (500 * counter));
            await source.Services.GetRequiredService<ElasticsearchClient>().Indices.RefreshAsync(Indices.All);

            result = (await store2.Advanced.AllProjectionProgress())
                .SingleOrDefault(x => x.ShardName == BeheerZoekProjectionHandler.ShardName.Identity)
                ?.Sequence;

            reachedSequence = result >= expectedSequence;
        }

        reachedSequence.Should().BeTrue();

        return await SmartHttpClient
            .Create(source, authenticatedClient, headers?.WithoutExpectedSequence())
            .GetWithRetryAsync<SearchVerenigingenResponse>(
                $"/v1/verenigingen/zoeken?q={HttpUtility.UrlEncode(query)}{AddOptionalSort(sort)}"
            );
    }

    private static string AddOptionalSort(string sort)
    {
        if (string.IsNullOrEmpty(sort))
            return string.Empty;

        return $"&sort={HttpUtility.UrlEncode(sort)}";
    }

    public static HttpClient CreateClientWithHeaders(this IAlbaHost source, HttpClient baseClient) =>
        SmartHttpClient.Create(source, baseClient).HttpClient;
}

public class SmartHttpClient
{
    private readonly HttpClient _client;
    private readonly RequestParameters.Result? _requestParameters;
    private readonly bool _shouldThrowOnCriteriaNotMet = true;

    private SmartHttpClient(
        HttpClient client,
        RequestParameters.Result? requestParameters,
        bool shouldThrowOnCriteriaNotMet = true
    )
    {
        _client = client;
        _requestParameters = requestParameters;
        _shouldThrowOnCriteriaNotMet = shouldThrowOnCriteriaNotMet;
    }

    public SmartHttpClient ShouldThrowOn412(bool shouldThrowOnCriteriaNotMet = true) =>
        new(_client, _requestParameters, shouldThrowOnCriteriaNotMet);

    public HttpClient HttpClient => _client;

    public async Task<TResponse?> GetWithRetryUntilAsync<TResponse>(
        string uri,
        Func<HttpResponseMessage, bool>? responseMeetsCriteria = null,
        ITestOutputHelper? outputHelper = null,
        Func<TResponse?, bool>? deSerializedResponseMeetsCriteria = null
    )
    {
        if (_requestParameters is not null)
            uri = EmbellishUri(uri, _requestParameters);

        responseMeetsCriteria ??= _ => true;
        deSerializedResponseMeetsCriteria ??= _ => true;

        const int maxRetries = 30;

        for (var attempt = 0; attempt < maxRetries; attempt++)
        {
            var response = await _client.GetAsync(uri);

            if (responseMeetsCriteria(response))
            {
                var json = await response.Content.ReadAsStringAsync();

                var deserializeObject = JsonConvert.DeserializeObject<TResponse>(json);

                if (!deSerializedResponseMeetsCriteria(deserializeObject))
                {
                    if (outputHelper is not null)
                        outputHelper.WriteLine(
                            $"Found a response that doesn't meet criteria. Attempt: {attempt}, Response: {json}"
                        );
                    await Task.Delay(100 + (attempt * 500));
                    continue;
                }

                return deserializeObject!;
            }

            await Task.Delay(1000 + (attempt * 500));
        }

        if (_shouldThrowOnCriteriaNotMet)
            throw new HttpRequestException(
                $"Failed to retrieve {uri} after {maxRetries} retries due to criteria not met."
            );

        return default;
    }

    public async Task<TResponse?> GetWithRetryAsync<TResponse>(string uri) =>
        await GetWithRetryUntilAsync<TResponse>(
            uri,
            response => response.StatusCode is not HttpStatusCode.PreconditionFailed and not HttpStatusCode.NotFound
        );

    public async Task<TResponse> GetAsync<TResponse>(string uri)
    {
        if (_requestParameters is not null)
            uri = EmbellishUri(uri, _requestParameters);

        var response = await _client.GetAsync(uri);

        var json = await response.Content.ReadAsStringAsync();

        return JsonConvert.DeserializeObject<TResponse>(json)!;
    }

    private static string EmbellishUri(string uri, RequestParameters.Result requestParameters)
    {
        if (requestParameters.ExpectedSequence is null)
            return uri;

        if (uri.Contains(WellknownParameters.ExpectedSequence))
            throw new InvalidOperationException("ExpectedSequence already in uri");

        if (uri.Contains("?"))
            uri += $"&{WellknownParameters.ExpectedSequence}={requestParameters.ExpectedSequence}";
        else
            uri += $"?{WellknownParameters.ExpectedSequence}={requestParameters.ExpectedSequence}";

        return uri;
    }

    public static SmartHttpClient Create(
        IAlbaHost host,
        HttpClient? baseClient,
        RequestParameters? requestParametersBuilder = null
    )
    {
        var requestParameters = requestParametersBuilder?.Build();
        var client = host.Server.CreateClient();

        if (baseClient != null)
        {
            AddHeaders(client, baseClient.DefaultRequestHeaders);
        }

        if (requestParameters is null)
            return new(client, null);

        AddHeaders(client, requestParameters.Headers);

        return new(client, requestParameters);
    }

    private static void AddHeaders(
        HttpClient client,
        IEnumerable<KeyValuePair<string, IEnumerable<string>>> baseClientDefaultRequestHeaders
    )
    {
        foreach (var header in baseClientDefaultRequestHeaders)
        {
            client.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
        }
    }

    public async Task<HttpResponseMessage> PostAsync(string uri, JsonContent create) =>
        await _client.PostAsync(uri, create);
}

public class RequestParameters
{
    private readonly Dictionary<string, string[]> _headers = new();
    private long? _expectedSequence;

    public RequestParameters With(string key, string value)
    {
        _headers[key] = [value];
        _expectedSequence = null;

        return this;
    }

    public RequestParameters V2() => With(WellknownHeaderNames.Version, WellknownVersions.V2);

    public RequestParameters WithExpectedSequence(long? expectedSequence)
    {
        _expectedSequence = expectedSequence;

        return this;
    }

    public Result Build() =>
        new(
            _headers
                .ToDictionary(x => x.Key, x => x.Value)
                .Select(x => new KeyValuePair<string, IEnumerable<string>>(x.Key, x.Value)),
            _expectedSequence
        );

    public record Result(IEnumerable<KeyValuePair<string, IEnumerable<string>>> Headers, long? ExpectedSequence);

    public RequestParameters WithoutExpectedSequence()
    {
        _expectedSequence = null;

        return this;
    }
}

public static class Headers
{
    public static RequestParameters None() => new();

    public static RequestParameters V2() => new RequestParameters().V2();
}
