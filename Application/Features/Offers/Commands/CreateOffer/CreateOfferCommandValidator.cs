using Domain.Constants;
using FluentValidation;

namespace Application.Features.Offers.Commands.CreateOffer
{
    public class CreateOfferCommandValidator : AbstractValidator<CreateOfferCommand>
    {
        public CreateOfferCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage(DomainErrors.Offer.TitleRequired)
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(1000);

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.Stock)
                .InclusiveBetween(1, 10000);

            RuleFor(x => x.OriginalPrice)
                .GreaterThan(0).WithMessage(DomainErrors.Offer.PricePositive);

            RuleFor(x => x.DiscountedPrice)
                .GreaterThan(0).WithMessage(DomainErrors.Offer.PricePositive)
                .LessThan(x => x.OriginalPrice).WithMessage(DomainErrors.Offer.DiscountTooHigh);

            RuleFor(x => x.StartDate)
                .NotEmpty();

            RuleFor(x => x.EndDate)
                .NotEmpty()
                .GreaterThan(x => x.StartDate).WithMessage(DomainErrors.Offer.InvalidDateRange);

            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.ImageFileName) || !string.IsNullOrWhiteSpace(x.NewImageBase64))
                .WithMessage("An offer image is required.") // Custom logic, defaults are too generic here
                .WithName("Image");

            RuleFor(x => x.MerchantId)
                .NotEmpty().WithMessage(DomainErrors.Merchant.IdentityRequired)
                .GreaterThan(0);
        }
    }
}