namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Registreer.MetRechtspersoonlijkheid;

using Asp.Versioning;
using AssociationRegistry.Admin.Api.Infrastructure;
using AssociationRegistry.Admin.Api.Infrastructure.CommandMiddleware;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Middleware;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger.Annotations;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger.Examples;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Validation;
using AssociationRegistry.Framework;
using AssociationRegistry.Hosts.Configuration.ConfigurationBindings;
using AssociationRegistry.Vereniging;
using Be.Vlaanderen.Basisregisters.Api;
using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingUitKbo;
using CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingZonderEigenRechtspersoonlijkheid.DuplicateVerenigingDetection;
using DecentraalBeheer.Vereniging;
using Examples;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RequestModels;
using ResultNet;
using Swashbuckle.AspNetCore.Filters;
using Wolverine;
using ProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ProblemDetails;
using ValidationProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ValidationProblemDetails;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[ApiRoute("verenigingen/kbo")]
[SwaggerGroup.Registratie]
public class RegistreerVerenigingUitKboController : ApiController
{
    private readonly AppSettings _appSettings;
    private readonly IValidator<RegistreerVerenigingUitKboRequest> _validator;
    private readonly IMessageBus _bus;

    public RegistreerVerenigingUitKboController(
        IValidator<RegistreerVerenigingUitKboRequest> validator,
        IMessageBus bus,
        AppSettings appSettings
    )
    {
        _validator = validator;
        _bus = bus;
        _appSettings = appSettings;
    }

    /// <summary>
    ///     Registreer een vereniging met rechtspersoonlijkheid vanuit de KBO.
    /// </summary>
    /// <remarks>
    ///     Bij het registreren van de vereniging wordt een sequentie teruggegeven via de `VR-Sequence` header.
    ///     Deze waarde kan gebruikt worden in andere endpoints om op te volgen of de zonet geregistreerde vereniging
    ///     al is doorgestroomd naar deze endpoints.
    ///
    ///     Met de `vr-namens` header gebeurt de registratie namens die vereniging: de historiek toont dan namens wie de
    ///     vereniging geregistreerd werd. De vereniging in `vr-namens` moet bestaan en mag niet verwijderd of dubbel zijn.
    ///     Was de vereniging al geregistreerd (200), dan verandert er niets.
    /// </remarks>
    /// <param name="request">De gegevens van de te registreren vereniging.</param>
    /// <param name="commandMetadataProvider"></param>
    /// <param name="initiator">Initiator header met als waarde de instantie die de registratie uitvoert.</param>
    /// <response code="200">De vereniging was reeds geregistreerd in het register.</response>
    /// <response code="202">De vereniging met rechtspersoonlijkheid werd geregistreerd.</response>
    /// <response code="400">Er was een probleem met de doorgestuurde waarden.</response>
    /// <response code="403">De vereniging in `vr-namens` bestaat niet, is verwijderd of is dubbel.</response>
    /// <response code="500">Er is een interne fout opgetreden.</response>
    [HttpPost("")]
    [ConsumesJson]
    [ProducesJson]
    [SwaggerRequestExample(
        typeof(RegistreerVerenigingUitKboRequest),
        typeof(RegistreerVerenigingUitKboRequestExamples)
    )]
    [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(InternalServerErrorResponseExamples))]
    [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(ProblemAndValidationProblemDetailsExamples))]
    [SwaggerResponseExample(StatusCodes.Status403Forbidden, typeof(NamensIsNietGemachtigdProblemDetailsExamples))]
    [LocationResponseHeader("De locatie van de geregistreerde vereniging.", StatusCodes.Status200OK)]
    [SequenceResponseHeader()]
    [ETagResponseHeader("De versie van de geregistreerde vereniging.")]
    [LocationResponseHeader("De locatie van de geregistreerde vereniging.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Post(
        [FromBody] RegistreerVerenigingUitKboRequest? request,
        [FromServices] ICommandMetadataProvider commandMetadataProvider,
        [FromServices] InitiatorProvider initiator
    )
    {
        await _validator.NullValidateAndThrowAsync(request);

        var command = request.ToCommand();

        var metadata = commandMetadataProvider.GetMetadata();
        var envelope = new CommandEnvelope<RegistreerVerenigingUitKboCommand>(command, metadata);

        var registratieResult = await _bus.InvokeAsync<Result>(envelope);

        return registratieResult switch
        {
            Result<CommandResult> commandResult => this.AcceptedCommand(_appSettings, commandResult.Data),
            Result<DuplicateKboFound> duplicateKboFound => DuplicateKboFoundResponse(
                _appSettings,
                duplicateKboFound.Data
            ),
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    private OkResult DuplicateKboFoundResponse(AppSettings appSettings, DuplicateKboFound data)
    {
        Response.Headers.Location = $"{appSettings.BaseUrl}/v1/verenigingen/{data.VCode}";

        return Ok();
    }
}
