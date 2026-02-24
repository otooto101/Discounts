using FluentValidation;

namespace Application.Features.Admin.Commands.RejectOffer
{
    public class RejectOfferCommandValidator : AbstractValidator<RejectOfferCommand>
    {
        public RejectOfferCommandValidator()
        {
            RuleFor(x => x.OfferId)
                .NotEmpty().WithMessage("Offer ID is required.")
                .GreaterThan(0).WithMessage("Invalid Offer ID.");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("A reason for rejection must be provided.")
                .MinimumLength(10).WithMessage("The rejection reason must be at least 10 characters long.")
                .MaximumLength(500).WithMessage("The rejection reason cannot exceed 500 characters.");
        }
    }
}
