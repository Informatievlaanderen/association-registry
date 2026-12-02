namespace AssociationRegistry.Admin.Api.Infrastructure.Wolverine.Pipelines;

using global::Wolverine;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingZonderEigenRechtspersoonlijkheid;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using Framework;

public static class RegistreerVzerPipeline
{
    public static void Setup(WolverineOptions options)
    {
        options
            .Policies.ForMessagesOfType<CommandEnvelope<RegistreerVerenigingZonderEigenRechtspersoonlijkheidCommand>>()
            .AddMiddleware(typeof(GeregistreerdNamensMiddleware))
            .AddMiddleware(typeof(GeefPersonenMiddleware))
            .AddMiddleware(typeof(EnrichLocatiesMiddleware))
            .AddMiddleware(typeof(DuplicateDetectionMiddleware));
    }
}
