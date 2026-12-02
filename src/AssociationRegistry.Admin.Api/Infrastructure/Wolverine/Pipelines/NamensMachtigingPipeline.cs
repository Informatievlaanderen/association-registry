namespace AssociationRegistry.Admin.Api.Infrastructure.Wolverine.Pipelines;

using global::Wolverine;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using Framework;

public static class NamensMachtigingPipeline
{
    /// <summary>
    ///     Only the commands that target a vereniging (<see cref="ITargetsVereniging" />) get the middleware: their
    ///     envelopes are an <c>ICommandEnvelope&lt;ITargetsVereniging&gt;</c>. It acts only with vr-namens.
    /// </summary>
    public static void Setup(WolverineOptions options)
    {
        options
            .Policies.ForMessagesOfType<ICommandEnvelope<ITargetsVereniging>>()
            .AddMiddleware(typeof(NamensMachtigingMiddleware));
    }
}
