namespace AssociationRegistry.Admin.Api.Infrastructure.ExceptionHandlers;

using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using Be.Vlaanderen.Basisregisters.BasicApiProblem;
using DecentraalBeheer.Vereniging.Koepels.Exceptions;

public class NamensIsNietGemachtigdExceptionHandler : DefaultExceptionHandler<NamensIsNietGemachtigdVoorVereniging>
{
    private readonly ProblemDetailsHelper _problemDetailsHelper;

    public NamensIsNietGemachtigdExceptionHandler(ProblemDetailsHelper problemDetailsHelper)
    {
        _problemDetailsHelper = problemDetailsHelper;
    }

    protected override ProblemDetails GetApiProblemFor(
        HttpContext context,
        NamensIsNietGemachtigdVoorVereniging exception
    ) =>
        new()
        {
            HttpStatus = StatusCodes.Status403Forbidden,
            Title = ProblemDetails.DefaultTitle,
            Detail = exception.Message,
            ProblemTypeUri = _problemDetailsHelper.GetExceptionTypeUriFor(exception),
            ProblemInstanceUri =
                $"{_problemDetailsHelper.GetInstanceBaseUri(context)}/{ProblemDetails.GetProblemNumber()}",
        };
}
