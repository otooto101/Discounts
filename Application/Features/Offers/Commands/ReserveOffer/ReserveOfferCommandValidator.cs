using FluentValidation;

namespace Application.Features.Offers.Commands.ReserveOffer
{
    public class ReserveOfferCommandValidator : AbstractValidator<ReserveOfferCommand>
    {
        public ReserveOfferCommandValidator()
        {
            RuleFor(x => x.OfferId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}