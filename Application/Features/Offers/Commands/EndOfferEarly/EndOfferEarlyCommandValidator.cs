using FluentValidation;

namespace Application.Features.Offers.Commands.EndOfferEarly
{
    public class EndOfferEarlyCommandValidator : AbstractValidator<EndOfferEarlyCommand>
    {
        public EndOfferEarlyCommandValidator()
        {
            RuleFor(x => x.OfferId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.MerchantId)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}