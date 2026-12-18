namespace AssociationRegistry.Admin.Api.WebApi.Verenigingen.Koepels.RequestModels;

using FluentValidation;
using Infrastructure.WebApi.Validation;
using DomainKoepelstatus = DecentraalBeheer.Vereniging.Koepels.Koepelstatus;

public class WijzigKoepelgegevensRequestValidator : AbstractValidator<WijzigKoepelgegevensRequest>
{
    public const string KoepelstatusMoetGeldigZijn = "De koepelstatus moet een geldige waarde hebben.";

    public WijzigKoepelgegevensRequestValidator()
    {
        RuleFor(request => request.Koepelstatus)
            .NotNull()
            .WithVeldIsVerplichtMessage(nameof(WijzigKoepelgegevensRequest.Koepelstatus));

        RuleFor(request => request.Koepelstatus)
            .Must(DomainKoepelstatus.IsValid)
            .When(request => request.Koepelstatus is not null)
            .WithMessage(KoepelstatusMoetGeldigZijn);
    }
}
