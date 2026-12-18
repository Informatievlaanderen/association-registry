namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Koepels.When_Wijzig_Koepelgegevens.RequestValidating;

using AssociationRegistry.Admin.Api.WebApi.Verenigingen.Koepels.RequestModels;
using FluentValidation.TestHelper;
using Xunit;
using ValidatorTest = Framework.ValidatorTest;

public class A_Valid_Request : ValidatorTest
{
    private readonly WijzigKoepelgegevensRequestValidator _validator = new();

    [Theory]
    [InlineData("Koepel")]
    [InlineData("GeenKoepel")]
    [InlineData("NietBepaald")]
    [InlineData("Onbekend")]
    [InlineData("onbekend")]
    [InlineData("koepel")]
    [InlineData("GEENKOEPEL")]
    [InlineData("nietBepaald")]
    public void Has_no_validation_errors(string koepelstatus)
    {
        var result = _validator.TestValidate(new WijzigKoepelgegevensRequest { Koepelstatus = koepelstatus });

        result.ShouldNotHaveAnyValidationErrors();
    }
}
