namespace AssociationRegistry.Admin.Api.Infrastructure.ExceptionHandlers;

using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using Be.Vlaanderen.Basisregisters.BasicApiProblem;

/// <summary>Answers an exception with a 403 and its message: the vereniging in vr-namens may not do the action.</summary>
public class ForbiddenExceptionHandler<TException> : DefaultExceptionHandler<TException>
    where TException : Exception
{
    private readonly ProblemDetailsHelper _problemDetailsHelper;

    public ForbiddenExceptionHandler(ProblemDetailsHelper problemDetailsHelper)
    {
        _problemDetailsHelper = problemDetailsHelper;
    }

    protected override ProblemDetails GetApiProblemFor(HttpContext context, TException exception) =>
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
