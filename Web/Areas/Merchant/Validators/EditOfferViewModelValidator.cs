using FluentValidation;
using Web.Areas.Merchant.Models;
using Web.Extensions;

namespace Web.Areas.Merchant.Validators
{
    public class EditOfferViewModelValidator : AbstractValidator<EditOfferViewModel>
    {
        public EditOfferViewModelValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Please provide a title for your discount.")
                .MaximumLength(100).WithMessage("The title is a bit too long (max 100 chars).");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Don't forget to describe what customers are getting!")
                .MaximumLength(1000).WithMessage("Description must be under 1000 characters.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Please select a category.")
                .NotEqual(0).WithMessage("Please select a valid category.");

            RuleFor(x => x.Stock)
                .GreaterThan(0).WithMessage("Stock must be at least 1.")
                .LessThanOrEqualTo(10000).WithMessage("Maximum stock allowed is 10,000.");

            RuleFor(x => x.EndDate)
                .GreaterThan(DateTime.Now).WithMessage("The offer must end at a future date and time.");

            RuleFor(x => x.NewImage)
                .Must(file => file.IsValidImage())
                .When(x => x.NewImage != null)
                .WithMessage("Only JPG, PNG, and WebP images are allowed.")
                .Must(file => file.IsUnderSizeLimit(2))
                .When(x => x.NewImage != null)
                .WithMessage("The image must be smaller than 2MB.");
        }
    }
}
