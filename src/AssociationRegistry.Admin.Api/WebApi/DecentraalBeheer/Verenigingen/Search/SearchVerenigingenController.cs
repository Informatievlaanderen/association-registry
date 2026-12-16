namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Search;

using System.Text.RegularExpressions;
using Adapters.DuplicateVerenigingDetectionService;
using Asp.Versioning;
using Be.Vlaanderen.Basisregisters.Api;
using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using Elastic.Clients.Elasticsearch;
using Examples;
using Exceptions;
using FluentValidation;
using Hosts.Configuration.ConfigurationBindings;
using Infrastructure;
using Infrastructure.WebApi;
using Infrastructure.WebApi.Swagger.Annotations;
using Microsoft.AspNetCore.Mvc;
using Queries;
using RequestModels;
using ResponseModels;
using Schema.Search;
using Swashbuckle.AspNetCore.Filters;
using ProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ProblemDetails;
using ValidationProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ValidationProblemDetails;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[ApiRoute("verenigingen")]
[SwaggerGroup.Opvragen]
public class SearchVerenigingenController : ApiController
{
    /// <summary>
    ///     Zoek verenigingen op.
    /// </summary>
    /// <remarks>
    ///     Dit endpoint laat toe verenigingen op te zoeken.
    ///     Voor de zoekterm `q` kan je gebruik maken van volledige termen, of gebruik maken van wildcards.
    ///     - `q=Liedekerke` zoekt in alle velden naar de volledige term,
    ///     - `q=Liedeke*` zoekt in alle velden naar een term die begint met 'Liedeke',
    ///     - `q=*kerke` zoekt in alle velden naar een term die eindigt op 'kerke',
    ///     - `q=*kerke*` zoekt in alle velden naar een term die 'kerke' bevat.
    ///
    ///     Om te zoeken binnen een bepaald veld, gebruik je de naam van het veld.
    ///     - `q=gemeente:Liedekerke`
    ///     - `q=korteNaam:DV*`
    ///
    ///     Om te zoeken op een genest veld, beschrijf je het pad naar het veld.
    ///     - `q=locaties.postcode:1000`
    ///
    ///     Om te zoeken of een vereniging actief is in een bepaalde regio, kan je gebruik maken van `geotags.identificatie`.
    ///     Er kan gezocht worden op zowel postcodes als werkingsgebieden (gemeente- of provincieniveau).
    ///
    ///     Bij gebruik van `geotags.identificatie` wordt automatisch rekening gehouden met de hiërarchie van werkingsgebieden:
    ///     - Wanneer je een **postcode** opgeeft, worden alle verenigingen met een locatie met deze postcode teruggegeven alsook de verenigingen met het bovenliggende werkingsgebied op gemeenteniveau of het bovenliggende werkingsgebied op provincieniveau.
    ///     - Wanneer je een **werkingsgebied op gemeenteniveau** opgeeft, worden alle verenigingen met een locatie met een van de onderliggende postcodes teruggegeven alsook de verenigingen met dit werkingsgebied of het bovenliggende werkingsgebied op provincieniveau.
    ///     - Wanneer je een **werkingsgebied op provincieniveau** opgeeft, worden alle verenigingen met een locatie met een van de onderliggende postcodes teruggegeven alsook de verenigingen met een van de onderliggende werkingsgebieden op gemeenteniveau of dit werkingsgebied.
    ///
    ///     Voorbeeld:
    ///     - `q=geotags.identificatie:9000` zoekt naar verenigingen met locatie in postcode 9000 of werkingsgebied gemeente Gent of werkingsgebied provincie Oost-Vlaanderen.
    ///     - `q=geotags.identificatie:BE23444021` zoekt naar verenigingen met locatie in postcode 9000, 9050,... of werkingsgebied gemeente Gent of werkingsgebied provincie Oost-Vlaanderen.
    ///     - `q=geotags.identificatie:BE23` zoekt naar verenigingen met locatie in postcode 9000, 9050, 9500, 9160,... of werkingsgebied gemeente Gent, Geraardsbergen, Lokeren,... of werkingsgebied provincie Oost-Vlaanderen.
    ///
    ///     ### Paginatie
    ///
    ///     Standaard gebruiken we een paginatie limiet van 50 verenigingen.
    ///     Om een andere limiet te gebruiken, geef je de parameter `limit` mee.
    ///     De maximum limiet die kan gebruikt worden is 1000.
    ///     - `q=...&amp;limit=100`
    ///
    ///     Om de volgende pagina's op te vragen, geef je de parameter `offset` mee.
    ///     - `q=...&amp;offset=50`
    ///     - `q=...&amp;offset=30&amp;limit=30`
    ///
    ///     Er kan enkel gepagineerd worden binnen de eerste 1000 resultaten.
    ///     Dit betekent dat de som van limit en offset nooit meer kan bedragen dan 1000.
    ///
    ///     ### Sortering
    ///
    ///     Standaard wordt aflopend gesorteerd op vCode.
    ///     Wil je een eigen sortering meegeven, kan je gebruik maken van `sort=veldNaam`.
    ///     - Zonder `sort` parameter wordt standaard aflopend gesorteerd op `vCode`.
    ///     - `sort=naam` sorteert oplopend op `naam`.
    ///     - `sort=-naam` sorteert aflopend op `naam`.
    ///
    ///     Om te zoeken op een genest veld, beschrijf je het pad naar het veld.
    ///     - `sort=verenigingstype.code`
    ///
    ///     Om te sorteren op meerdere velden, combineer je de verschillende velden gescheiden door een komma.
    ///     - `sort=verenigingstype.code,-naam`
    ///
    ///     De volgende velden worden ondersteund voor gebruik bij het sorteren:
    ///     - `vCode`
    ///     - `verenigingstype.code`
    ///     - `verenigingstype.beschrijving`
    ///     - `roepnaam`
    ///     - `naam`
    ///     - `korteNaam`
    ///     - `doelgroep.minimumleeftijd`
    ///     - `doelgroep.maximumleeftijd`
    ///
    ///     Het gedrag van het sorteren op andere velden kan niet gegarandeerd worden.
    ///
    ///     ### Namens een vereniging
    ///
    ///     Met de `vr-namens` header zoekt een vereniging zelf. Ze vindt dan zichzelf, en als koepel haar leden met een
    ///     actief lidmaatschap en haar subverenigingen, als ze de privacyverklaring aanvaard heeft en niet gestopt is.
    ///     Gestopte leden en subverenigingen worden niet gevonden.
    /// </remarks>
    /// <param name="q">De querystring.</param>
    /// <param name="sort">De velden om op te sorteren.</param>
    /// <param name="paginationQueryParams">De paginatie parameters.</param>
    /// <param name="query"></param>
    /// <param name="leesmachtiging"></param>
    /// <param name="validator"></param>
    /// <param name="logger"></param>
    /// <param name="appSettings"></param>
    /// <param name="version">De versie van dit endpoint.</param>
    /// <param name="namens">De vCode van de vereniging die zoekt.</param>
    /// <param name="cancellationToken"></param>
    /// <response code="200">Indien de zoekopdracht succesvol was.</response>
    /// <response code="400">Er was een probleem met de doorgestuurde waarden.</response>
    /// <response code="500">Er is een interne fout opgetreden.</response>
    [HttpGet("zoeken")]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(SearchVerenigingenResponseExamples))]
    [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(ProblemAndValidationProblemDetailsExamples))]
    [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(InternalServerErrorResponseExamples))]
    [ProducesResponseType(typeof(SearchVerenigingenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesJson]
    public async Task<IActionResult> Zoeken(
        [FromQuery] string? q,
        [FromQuery] string? sort,
        [FromQuery] PaginationQueryParams paginationQueryParams,
        [FromServices] IBeheerVerenigingenZoekQuery query,
        [FromServices] INamensLeesmachtiging leesmachtiging,
        [FromServices] IValidator<PaginationQueryParams> validator,
        [FromServices] ILogger<SearchVerenigingenController> logger,
        [FromServices] AppSettings appSettings,
        [FromHeader(Name = WellknownHeaderNames.Version)] string? version,
        [FromHeader(Name = WellknownHeaderNames.Namens)] string? namens,
        CancellationToken cancellationToken
    )
    {
        await validator.ValidateAndThrowAsync(paginationQueryParams, cancellationToken);
        q ??= "*";

        var namensVCode = VrNamensHeader.Optioneel(namens);

        var namensZoekfilter = namensVCode is null
            ? null
            : await leesmachtiging.Zoekfilter(namensVCode, cancellationToken);

        try
        {
            var searchResponse = await query.ExecuteAsync(
                new BeheerVerenigingenZoekFilter(q, sort, paginationQueryParams) { Namens = namensZoekfilter },
                cancellationToken
            );

            if (searchResponse.ApiCallDetails.HttpStatusCode == 400)
                return MapBadRequest(logger, searchResponse);

            if (!searchResponse.IsValidResponse)
            {
                logger.LogError("Elasticsearch returned an invalid response: {Debug}", searchResponse.DebugInformation);
                throw new ElasticSearchException("Elasticsearch returned an invalid response.");
            }

            var responseMapper = new SearchVerenigingenResponseMapper(appSettings, version);
            var response = responseMapper.ToSearchVereningenResponse(logger, searchResponse, paginationQueryParams, q);

            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during Elasticsearch search");
            throw;
        }
    }

    private IActionResult MapBadRequest(ILogger logger, SearchResponse<VerenigingZoekDocument> searchResponse)
    {
        var debugInfo = searchResponse.DebugInformation;

        var match = Regex.Match(
            debugInfo,
            pattern: @"No mapping found for \[(.*?)(?:\.keyword)?\] in order to sort on",
            RegexOptions.IgnoreCase | RegexOptions.Multiline
        );

        logger.LogError("Fout bij het aanroepen van ElasticSearch: {DebugInformation}", debugInfo);

        if (match.Success)
            throw new ZoekOpdrachtBevatOnbekendeSorteerVelden(match.Groups[1].Value);

        throw new ZoekOpdrachtWasIncorrect();
    }
}
