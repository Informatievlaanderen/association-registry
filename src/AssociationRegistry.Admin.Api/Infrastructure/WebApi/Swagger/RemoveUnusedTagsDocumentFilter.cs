namespace AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger;

using System.Collections.Generic;
using System.Linq;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// Swashbuckle lists a tag per controller on the document, but TagByApiExplorerSettingsOperationFilter retags every
/// operation with its ApiExplorerSettings group name. The leftover controller tags show up as empty sections in ReDoc.
/// </summary>
public class RemoveUnusedTagsDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        if (swaggerDoc.Tags is null)
            return;

        var usedTagNames = swaggerDoc
            .Paths.Values.SelectMany(path => path.Operations?.Values ?? Enumerable.Empty<OpenApiOperation>())
            .SelectMany(operation => operation.Tags ?? Enumerable.Empty<OpenApiTagReference>())
            .Select(tag => tag.Name)
            .ToHashSet();

        swaggerDoc.Tags = swaggerDoc.Tags.Where(tag => usedTagNames.Contains(tag.Name)).ToHashSet();
    }
}
