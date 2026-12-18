namespace AssociationRegistry.Admin.Api.Infrastructure.Wolverine.Pipelines;

using global::Wolverine;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using Framework;

public static class GeregistreerdNamensPipeline
{
    /// <summary>
    ///     Every registration (<see cref="IRegistreertVereniging" />): VZER and KBO. Their envelopes are an
    ///     <c>ICommandEnvelope&lt;IRegistreertVereniging&gt;</c>. It acts only with vr-namens.
    /// </summary>
    public static void Setup(WolverineOptions options)
    {
        options
            .Policies.ForMessagesOfType<ICommandEnvelope<IRegistreertVereniging>>()
            .AddMiddleware(typeof(GeregistreerdNamensMiddleware));
    }
}
