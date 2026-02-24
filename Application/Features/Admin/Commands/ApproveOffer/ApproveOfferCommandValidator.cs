using FluentValidation;

namespace Application.Features.Admin.Commands.ApproveOffer
{
    public class ApproveOfferCommandValidator : AbstractValidator<ApproveOfferCommand>
    {
        public ApproveOfferCommandValidator()
        {
            RuleFor(v => v.OfferId)
                .NotEmpty().WithMessage("Offer ID is required.")
                .GreaterThan(0).WithMessage("Invalid Offer ID.");
        }
    }
}