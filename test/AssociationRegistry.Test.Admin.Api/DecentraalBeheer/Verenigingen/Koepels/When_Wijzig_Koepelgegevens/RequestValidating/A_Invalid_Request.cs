namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Koepels.When_Wijzig_Koepelgegevens.RequestValidating;

using AssociationRegistry.Admin.Api.WebApi.Verenigingen.Koepels.RequestModels;
using FluentValidation.TestHelper;
using Framework;
using Xunit;
using ValidatorTest = Framework.ValidatorTest;

public class A_Invalid_Request : ValidatorTest
{
    private readonly WijzigKoepelgegevensRequestValidator _validator = new();

    [Fact]
    public void Has_validation_error_when_koepelstatus_is_missing()
    {
        var result = _validator.TestValidate(new WijzigKoepelgegevensRequest());

        result
            .ShouldHaveValidationErrorFor(request => request.Koepelstatus)
            .WithVeldIsVerplichtErrorMessage(nameof(WijzigKoepelgegevensRequest.Koepelstatus));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" Koepel")]
    [InlineData("Niet Bepaald")]
    [InlineData("Ongekend")]
    [InlineData("SUB")]
    public void Has_validation_error_when_koepelstatus_is_invalid(string koepelstatus)
    {
        var result = _validator.TestValidate(new WijzigKoepelgegevensRequest { Koepelstatus = koepelstatus });

        result
            .ShouldHaveValidationErrorFor(request => request.Koepelstatus)
            .WithErrorMessage(WijzigKoepelgegevensRequestValidator.KoepelstatusMoetGeldigZijn);
    }
}
