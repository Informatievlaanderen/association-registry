namespace AssociationRegistry.Test.Admin.Api.Documentation.When_Removing_Unused_Tags;

using AssociationRegistry.Admin.Api.Infrastructure.WebApi.Swagger;
using FluentAssertions;
using Microsoft.OpenApi;
using Xunit;

public class Then_Only_Tags_Used_By_An_Operation_Remain
{
    private const string GroupTag = "Decentraal beheer van verenigingen";
    private const string ControllerTag = "DetailVerenigingen";

    [Fact]
    public void With_A_Controller_Tag_No_Operation_Uses()
    {
        var document = new OpenApiDocument
        {
            Tags = new HashSet<OpenApiTag> { new() { Name = ControllerTag } },
            Paths = new OpenApiPaths(),
        };

        document.Paths.Add(
            "/v1/verenigingen/{vCode}",
            new OpenApiPathItem
            {
                Operations = new Dictionary<HttpMethod, OpenApiOperation>
                {
                    {
                        HttpMethod.Get,
                        new OpenApiOperation { Tags = new HashSet<OpenApiTagReference> { new(GroupTag, document) } }
                    },
                },
            }
        );

        new RemoveUnusedTagsDocumentFilter().Apply(document, context: null!);

        document.Tags.Should().BeEmpty();
    }

    [Fact]
    public void With_A_Tag_An_Operation_Uses()
    {
        var document = new OpenApiDocument
        {
            Tags = new HashSet<OpenApiTag>
            {
                new() { Name = GroupTag },
                new() { Name = ControllerTag },
            },
            Paths = new OpenApiPaths(),
        };

        document.Paths.Add(
            "/v1/verenigingen/{vCode}",
            new OpenApiPathItem
            {
                Operations = new Dictionary<HttpMethod, OpenApiOperation>
                {
                    {
                        HttpMethod.Get,
                        new OpenApiOperation { Tags = new HashSet<OpenApiTagReference> { new(GroupTag, document) } }
                    },
                },
            }
        );

        new RemoveUnusedTagsDocumentFilter().Apply(document, context: null!);

        document.Tags.Should().ContainSingle().Which.Name.Should().Be(GroupTag);
    }
}
