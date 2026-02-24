using FluentValidation;

namespace Application.Features.Merchants.Queries.GetMerchantOfferDetails
{
    public class GetMerchantOfferDetailsQueryValidator : AbstractValidator<GetMerchantOfferDetailsQuery>
    {
        public GetMerchantOfferDetailsQueryValidator()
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