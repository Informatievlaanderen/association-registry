namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Subtype;

using System.Diagnostics;
using Asp.Versioning;
using Be.Vlaanderen.Basisregisters.Api;
using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using CommandHandling.DecentraalBeheer.Acties.Subtype;
using DecentraalBeheer.Vereniging;
using Examples;
using Extensions;
using FluentValidation;
using Framework;
using Infrastructure;
using Infrastructure.CommandMiddleware;
using Infrastructure.WebApi;
using Infrastructure.WebApi.Swagger.Annotations;
using Infrastructure.WebApi.Swagger.Examples;
using Infrastructure.WebApi.Validation;
using Microsoft.AspNetCore.Mvc;
using RequestModels;
using Swashbuckle.AspNetCore.Filters;
using Wolverine;
using ProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ProblemDetails;
using ValidationProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ValidationProblemDetails;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[ApiRoute("verenigingen")]
[SwaggerGroup.DecentraalBeheer]
public class WijzigSubtypeController : ApiController
{
    private readonly IMessageBus _messageBus;

    public WijzigSubtypeController(IMessageBus messageBus)
    {
        _messageBus = messageBus;
    }

    /// <summary>
    ///     Wijzig het subtype van een vereniging.
    /// </summary>
    /// <remarks>
    ///     Met deze actie kan het subtype van de vereniging worden verfijnd naar feitelijke vereniging,
    ///     subvereniging, of niet bepaald.
    ///
    ///     Bij het verfijnen naar subvereniging is het meegeven van aanvullende gegevens verplicht.
    ///     Deze aanvullende gegevens kunnen gewijzigd worden via dit endpoint, door opnieuw te
    ///     verfijnen naar subvereniging met de gewijzigde aanvullende gegevens.
    ///
    ///     Enkel de koepel kan een vereniging tot haar subvereniging maken of die subvereniging wijzigen. Bij het
    ///     verfijnen naar subvereniging is de `vr-namens` header daarom verplicht en moet die de vCode van de koepel
    ///     bevatten: de waarde van `andereVereniging`, of zonder `andereVereniging` de koepel waarvan de vereniging
    ///     al subvereniging is. De vereniging in `andereVereniging` moet als koepel geïdentificeerd zijn: de koepelstatus
    ///     wordt nooit automatisch gezet.
    ///
    ///     Na het uitvoeren van deze actie wordt een sequentie teruggegeven via de `VR-Sequence` header.
    ///     Deze waarde kan gebruikt worden in andere endpoints om op te volgen of de aanpassing
    ///     al is doorgestroomd naar deze endpoints.
    /// </remarks>
    /// <param name="vCode">De VCode van de vereniging.</param>
    /// <param name="request"></param>
    /// <param name="validator"></param>
    /// <param name="metadataProvider"></param>
    /// <param name="ifMatch">If-Match header met ETag van de laatst gekende versie van de vereniging.</param>
    /// <param name="namens">De vCode van de koepel. Verplicht bij het verfijnen naar of wijzigen van een subvereniging.</param>
    /// <param name="cancellationToken"></param>
    /// <response code="200">Er waren geen wijzigingen.</response>
    /// <response code="202">Het subtype van de vereniging werd aangepast.</response>
    /// <response code="400">Er was een probleem met de doorgestuurde waarden.</response>
    /// <response code="412">De gevraagde vereniging heeft niet de verwachte sequentiewaarde.</response>
    /// <response code="500">Er is een interne fout opgetreden.</response>
    [HttpPatch("{vCode}/subtype")]
    [ConsumesJson]
    [ProducesJson]
    [SwaggerRequestExample(typeof(WijzigSubtypeRequest), typeof(WijzigSubtypeRequestExamples))]
    [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(InternalServerErrorResponseExamples))]
    [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(ProblemAndValidationProblemDetailsExamples))]
    [SwaggerResponseExample(StatusCodes.Status412PreconditionFailed, typeof(PreconditionFailedProblemDetailsExamples))]
    [SequenceResponseHeader()]
    [ETagResponseHeader("De versie van de aangepaste vereniging.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status412PreconditionFailed)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> WijzigSubtype(
        [FromRoute] string vCode,
        [FromBody] WijzigSubtypeRequest request,
        [FromServices] IValidator<WijzigSubtypeRequest> validator,
        [FromServices] ICommandMetadataProvider metadataProvider,
        [FromHeader(Name = "If-Match")] string? ifMatch = null,
        [FromHeader(Name = WellknownHeaderNames.Namens)] string? namens = null,
        CancellationToken cancellationToken = default
    )
    {
        await validator.NullValidateAndThrowAsync(request, cancellationToken);

        var metaData = metadataProvider.GetMetadata(IfMatchParser.ParseIfMatch(ifMatch));

        var gewenstSubtype = VerenigingssubtypeCode.Parse(request.Subtype);

        if (gewenstSubtype.IsFeitelijkeVereniging)
        {
            return await Handle(
                request.ToVerfijnSubtypeNaarFeitelijkeVerenigingCommand(vCode),
                metaData,
                cancellationToken
            );
        }

        if (gewenstSubtype.IsNietBepaald)
        {
            return await Handle(request.ToZetSubtypeTerugNaarNietBepaaldCommand(vCode), metaData, cancellationToken);
        }

        if (gewenstSubtype.IsSubVereniging)
        {
            return await Handle(
                request.ToWijzigSubtypeCommand(vCode, VrNamensHeader.Verplicht(namens)),
                metaData,
                cancellationToken
            );
        }

        throw new UnreachableException(
            $"Unexpected verenigingssubtype '{request.Subtype}'. Validation should have prevented this."
        );
    }

    private async Task<IActionResult> Handle<TCommand>(
        TCommand command,
        CommandMetadata metaData,
        CancellationToken cancellationToken = default
    )
    {
        var envelope = new CommandEnvelope<TCommand>(command, metaData);
        var commandResult = await _messageBus.InvokeAsync<CommandResult>(envelope, cancellationToken);

        return this.PatchResponse(commandResult);
    }
}
