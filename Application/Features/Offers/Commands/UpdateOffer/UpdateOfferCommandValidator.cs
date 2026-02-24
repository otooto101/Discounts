using Domain.Constants;
using FluentValidation;

namespace Application.Features.Offers.Commands.UpdateOffer
{
    public class UpdateOfferCommandValidator : AbstractValidator<UpdateOfferCommand>
    {
        public UpdateOfferCommandValidator()
        {
            RuleFor(x => x.OfferId)
                .GreaterThan(0);

            RuleFor(x => x.MerchantId)
                .GreaterThan(0)
                .WithMessage(DomainErrors.Merchant.IdentityRequired);

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage(DomainErrors.Offer.TitleRequired)
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(1000);

            RuleFor(x => x.CategoryId)
                .GreaterThan(0);

            RuleFor(x => x.Stock)
                .InclusiveBetween(1, 10000);

            RuleFor(x => x.EndDate)
                .NotEmpty()
                .GreaterThan(DateTime.UtcNow);

            RuleFor(x => x.ImageFileName)
                .MaximumLength(255)
                .When(x => !string.IsNullOrEmpty(x.ImageFileName));
        }
    }
}