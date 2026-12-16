namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Detail;

using Asp.Versioning;
using AssociationRegistry.Admin.Api.Infrastructure;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.ResponseWriter;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger.Annotations;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger.Examples;
using AssociationRegistry.Admin.Api.Queries;
using AssociationRegistry.Admin.Schema.Detail;
using AssociationRegistry.Hosts.Configuration.ConfigurationBindings;
using Be.Vlaanderen.Basisregisters.Api;
using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using Examples;
using Microsoft.AspNetCore.Mvc;
using ResponseModels;
using SequenceGuarding;
using Swashbuckle.AspNetCore.Filters;
using ProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ProblemDetails;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[ApiRoute("verenigingen")]
[SwaggerGroup.Opvragen]
public class DetailVerenigingenController : ApiController
{
    private readonly AppSettings _appSettings;

    public DetailVerenigingenController(AppSettings appSettings)
    {
        _appSettings = appSettings;
    }

    /// <summary>
    ///     Vraag het detail van een vereniging op.
    /// </summary>
    /// <remarks>
    ///     Met de `vr-namens` header leest een vereniging zelf. Ze mag dan haar eigen detail lezen, en als koepel dat van
    ///     haar actieve leden en subverenigingen, als ze de privacyverklaring aanvaard heeft en niet gestopt is. Dat zijn
    ///     dezelfde regels als bij het wijzigen.
    /// </remarks>
    /// <param name="sequenceGuarder"></param>
    /// <param name="problemDetailsHelper"></param>
    /// <param name="detailQuery"></param>
    /// <param name="getNamesForVCodesQuery"></param>
    /// <param name="responseWriter"></param>
    /// <param name="leesmachtiging"></param>
    /// <param name="vCode">De vCode van de vereniging</param>
    /// <param name="expectedSequence">Sequentiewaarde verkregen bij creatie of aanpassing vereniging.</param>
    /// <param name="version">De versie van dit endpoint.</param>
    /// <param name="namens">De vCode van de vereniging die leest.</param>
    /// <param name="cancellationToken"></param>
    /// <response code="200">Het detail van een vereniging</response>
    /// <response code="400">Er was een probleem met de doorgestuurde waarden.</response>
    /// <response code="403">De vereniging in `vr-namens` mag deze vereniging niet lezen.</response>
    /// <response code="404">De gevraagde vereniging werd niet gevonden</response>
    /// <response code="412">Het detail van de gevraagde vereniging heeft niet de verwachte sequentiewaarde.</response>
    /// <response code="500">Er is een interne fout opgetreden.</response>
    [HttpGet("{vCode}")]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DetailVerenigingResponseExamples))]
    [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(InternalServerErrorResponseExamples))]
    [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(BadRequestProblemDetailsExamples))]
    [SwaggerResponseExample(StatusCodes.Status403Forbidden, typeof(NamensIsNietGemachtigdProblemDetailsExamples))]
    [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(NotFoundProblemDetailsExamples))]
    [SwaggerResponseExample(
        StatusCodes.Status412PreconditionFailed,
        typeof(DetailPreconditionFailedProblemDetailsExamples)
    )]
    [ETagResponseHeader("De versie van de aangepaste vereniging.", StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(DetailVerenigingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status412PreconditionFailed)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesJson]
    public async Task<IActionResult> Detail(
        [FromServices] ISequenceGuarder<BeheerVerenigingDetailDocument> sequenceGuarder,
        [FromServices] IBeheerVerenigingDetailQuery detailQuery,
        [FromServices] IGetNamesForVCodesQuery getNamesForVCodesQuery,
        [FromServices] IResponseWriter responseWriter,
        [FromServices] INamensLeesmachtiging leesmachtiging,
        [FromRoute] string vCode,
        [FromQuery] long? expectedSequence,
        [FromHeader(Name = WellknownHeaderNames.Version)] string? version,
        [FromHeader(Name = WellknownHeaderNames.Namens)] string? namens,
        CancellationToken cancellationToken
    )
    {
        var namensVCode = VrNamensHeader.Optioneel(namens);

        await sequenceGuarder.ThrowIfSequenceNotReached(expectedSequence);

        var maybeVereniging = await detailQuery.ExecuteAsync(
            new BeheerVerenigingDetailFilter(vCode),
            cancellationToken
        );

        if (maybeVereniging is not { } vereniging)
            return await responseWriter.WriteNotFoundProblemDetailsAsync(Response, ValidationMessages.Status404Detail);

        if (maybeVereniging.Deleted)
            return await responseWriter.WriteNotFoundProblemDetailsAsync(Response, ValidationMessages.Status404Deleted);

        await leesmachtiging.ThrowIfNietGemachtigd(namensVCode, vereniging.VCode, cancellationToken);

        responseWriter.AddETagHeader(Response, vereniging.Metadata.Version);

        var andereVerenigingen = vereniging.Lidmaatschappen.Select(x => x.AndereVereniging).ToArray();

        var maybeSubvereniging = maybeVereniging.SubverenigingVan?.AndereVereniging;

        if (maybeSubvereniging is not null && !andereVerenigingen.Contains(maybeSubvereniging))
            andereVerenigingen = andereVerenigingen.Append(maybeSubvereniging).ToArray();

        var namenVoorVCodes = await getNamesForVCodesQuery.ExecuteAsync(
            new GetNamesForVCodesFilter(andereVerenigingen),
            cancellationToken
        );

        var mapper = new BeheerVerenigingDetailMapper(
            _appSettings,
            new VerplichteVerplichteNamenVoorVCodesMapper(namenVoorVCodes),
            version
        );
        var mappedDetail = mapper.Map(vereniging);

        return Ok(mappedDetail);
    }
}
