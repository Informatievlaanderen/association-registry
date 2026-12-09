namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Koepels;

using Asp.Versioning;
using AssociationRegistry.Admin.Api.Infrastructure;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger.Annotations;
using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger.Examples;
using AssociationRegistry.Admin.Schema.Koepelrelaties;
using AssociationRegistry.Framework;
using Be.Vlaanderen.Basisregisters.Api;
using Be.Vlaanderen.Basisregisters.Api.Exceptions;
using DecentraalBeheer.Relatieaanvragen;
using DecentraalBeheer.Vereniging;
using DecentraalBeheer.Vereniging.Koepels;
using DecentraalBeheer.Vereniging.Koepels.Exceptions;
using Examples;
using Marten;
using Microsoft.AspNetCore.Mvc;
using ResponseModels;
using SequenceGuarding;
using Swashbuckle.AspNetCore.Filters;
using ProblemDetails = Be.Vlaanderen.Basisregisters.BasicApiProblem.ProblemDetails;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[ApiRoute("verenigingen")]
[SwaggerGroup.Opvragen]
public class KoepelgegevensController : ApiController
{
    /// <summary>
    ///     Vraag de koepelgegevens van een koepel op, met haar leden en subverenigingen.
    /// </summary>
    /// <remarks>
    ///     Een koepel kan duizenden leden hebben, daarom staan ze niet in het detail van de vereniging.
    ///
    ///     De leden zijn de actieve verenigingen met een actief lidmaatschap bij de koepel: status actief en vandaag
    ///     binnen de geldigheidsperiode. De subverenigingen zijn de actieve verenigingen met subtype subvereniging van
    ///     de koepel. Een gestopte of als dubbel gemarkeerde vereniging staat niet in de lijsten. De koepel kan haar
    ///     detail en historiek wel nog lezen.
    ///
    ///     Enkel een vereniging die als koepel geïdentificeerd is, heeft leden en subverenigingen.
    /// </remarks>
    /// <param name="sequenceGuarder"></param>
    /// <param name="documentStore"></param>
    /// <param name="problemDetailsHelper"></param>
    /// <param name="clock"></param>
    /// <param name="vCode">De vCode van de koepel.</param>
    /// <param name="expectedSequence">Sequentiewaarde verkregen bij creatie of aanpassing van een vereniging.</param>
    /// <param name="cancellationToken"></param>
    /// <response code="200">De koepelgegevens, met de leden en subverenigingen.</response>
    /// <response code="400">Er was een probleem met de doorgestuurde waarden, of de vereniging is geen koepel.</response>
    /// <response code="404">De gevraagde vereniging werd niet gevonden.</response>
    /// <response code="412">De leden en subverenigingen hebben niet de verwachte sequentiewaarde.</response>
    /// <response code="500">Er is een interne fout opgetreden.</response>
    [HttpGet("{vCode}/koepelgegevens")]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(KoepelgegevensResponseExamples))]
    [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(BadRequestProblemDetailsExamples))]
    [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(NotFoundProblemDetailsExamples))]
    [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(InternalServerErrorResponseExamples))]
    [ProducesResponseType(typeof(KoepelgegevensResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status412PreconditionFailed)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesJson]
    public async Task<IActionResult> Koepelgegevens(
        [FromServices] ISequenceGuarder<KoepelgegevensDocument> sequenceGuarder,
        [FromServices] IDocumentStore documentStore,
        [FromServices] ProblemDetailsHelper problemDetailsHelper,
        [FromServices] IClock clock,
        [FromRoute] string vCode,
        [FromQuery] long? expectedSequence,
        CancellationToken cancellationToken
    )
    {
        // An invalid vCode gives a 400.
        var koepelVCode = VCode.Create(vCode);

        await sequenceGuarder.ThrowIfSequenceNotReached(expectedSequence);

        await using var session = documentStore.QuerySession();

        var koepel = await session.LoadAsync<KoepelgegevensDocument>(koepelVCode.Value, cancellationToken);

        if (koepel is null)
            return await Response.WriteNotFoundProblemDetailsAsync(
                problemDetailsHelper,
                ValidationMessages.Status404Detail
            );

        if (!Koepelstatus.Parse(koepel.Koepelstatus).IsKoepel)
            throw new VerenigingIsGeenKoepel();

        var relaties = await session
            .Query<KoepelrelatieDocument>()
            .Where(x => x.KoepelVCode == koepelVCode.Value)
            .Where(KoepelrelatieDocument.IsActiefOp(clock.Today))
            .Where(KoepelrelatieDocument.VerenigingIsActief)
            .OrderBy(x => x.VCode)
            .ToListAsync(cancellationToken);

        return Ok(
            new KoepelgegevensResponse
            {
                VCode = koepel.VCode,
                Status = koepel.Status,
                Koepelgegevens = new KoepelgegevensMetRelaties
                {
                    Koepelstatus = koepel.Koepelstatus,
                    PrivacyVerklaringGeaccepteerd = koepel.PrivacyVerklaringGeaccepteerd,
                    Leden = Map(relaties, RelatieType.Lidmaatschap),
                    Subverenigingen = Map(relaties, RelatieType.Subvereniging),
                },
            }
        );
    }

    private static KoepelrelatieResponse[] Map(IEnumerable<KoepelrelatieDocument> relaties, RelatieType relatietype) =>
        relaties
            .Where(x => x.Relatietype == relatietype.Value)
            .Select(x => new KoepelrelatieResponse { VCode = x.VCode, Naam = x.Naam })
            .ToArray();
}
