using FluentValidation;

namespace Application.Features.Offers.Commands.DeleteOffer
{
    public class DeleteOfferCommandValidator : AbstractValidator<DeleteOfferCommand>
    {
        public DeleteOfferCommandValidator()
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