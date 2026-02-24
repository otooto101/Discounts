using FluentValidation;
using Web.Areas.Merchant.Models;

namespace Web.Areas.Merchant.Validators
{
    public class CreateOfferViewModelValidator : AbstractValidator<CreateOfferViewModel>
    {
        public CreateOfferViewModelValidator()
        {
            RuleFor(x => x.DiscountedPrice)
                .LessThan(x => x.OriginalPrice)
                .WithMessage("Discounted price must be strictly lower than the original price!")
                .When(x => x.DiscountedPrice.HasValue && x.OriginalPrice.HasValue);

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("The offer must end after it starts.")
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue);

            RuleFor(x => x.StartDate)
                .GreaterThanOrEqualTo(DateTime.Today)
                .WithMessage("Start date cannot be in the past.")
                .When(x => x.StartDate.HasValue);
        }
    }
}
