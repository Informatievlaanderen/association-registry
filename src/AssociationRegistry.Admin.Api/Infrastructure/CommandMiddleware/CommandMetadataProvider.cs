namespace AssociationRegistry.Admin.Api.Infrastructure.CommandMiddleware;

using AssociationRegistry.Framework;
using DecentraalBeheer.Vereniging;
using NodaTime;
using WebApi.Middleware;

internal class CommandMetadataProvider : ICommandMetadataProvider
{
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly InitiatorProvider _initiatorProvider;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CommandMetadataProvider(
        ICorrelationIdProvider correlationIdProvider,
        InitiatorProvider initiatorProvider,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _correlationIdProvider = correlationIdProvider;
        _initiatorProvider = initiatorProvider;
        _httpContextAccessor = httpContextAccessor;
    }

    public CommandMetadata GetMetadata(long? expectedVersion = null) =>
        new(
            _initiatorProvider.Value,
            SystemClock.Instance.GetCurrentInstant(),
            Guid.Parse(_correlationIdProvider.CorrelationId),
            expectedVersion,
            Namens: Namens()
        );

    /// <summary>
    ///     vr-namens is optional on every request. The VCode checks its own format: an invalid value is a 400, on every
    ///     endpoint.
    /// </summary>
    private VCode? Namens()
    {
        var namens = _httpContextAccessor.HttpContext?.Request.Headers[WellknownHeaderNames.Namens].ToString();

        return string.IsNullOrWhiteSpace(namens) ? null : VCode.Create(namens.Trim());
    }
}
