namespace AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger.Examples;

using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.Hosts.Configuration.ConfigurationBindings;
using AssociationRegistry.Resources;
using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using Be.Vlaanderen.Basisregisters.BasicApiProblem;
using Swashbuckle.AspNetCore.Filters;

/// <summary>The 403 when the vereniging in vr-namens may not read or change the vereniging.</summary>
public class NamensIsNietGemachtigdProblemDetailsExamples : IExamplesProvider<ProblemDetails>
{
    private readonly ProblemDetailsHelper _helper;
    private readonly AppSettings _appSettings;

    public NamensIsNietGemachtigdProblemDetailsExamples(ProblemDetailsHelper helper, AppSettings appSettings)
    {
        _helper = helper;
        _appSettings = appSettings;
    }

    public ProblemDetails GetExamples() =>
        new()
        {
            HttpStatus = StatusCodes.Status403Forbidden,
            Title = ProblemDetails.DefaultTitle,
            Detail = ExceptionMessages.NamensIsNietGemachtigdVoorVereniging,
            ProblemTypeUri = _helper.GetExceptionTypeUriFor<NamensIsNietGemachtigdVoorVereniging>(),
            ProblemInstanceUri = $"{_appSettings.BaseUrl}/v1/foutmeldingen/{ProblemDetails.GetProblemNumber()}",
        };
}
