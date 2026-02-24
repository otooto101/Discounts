using Domain.Constants;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Merchants.Queries.GetMerchantOffers
{
    public class GetMerchantOffersQueryValidator : AbstractValidator<GetMerchantOffersQuery>
    {
        public GetMerchantOffersQueryValidator()
        {
            RuleFor(x => x.MerchantId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.SearchTerm)
                .MaximumLength(50)
                .When(x => !string.IsNullOrEmpty(x.SearchTerm));

            RuleFor(x => x.Status)
                .IsEnumName(typeof(OfferStatus), caseSensitive: false)
                .WithMessage(DomainErrors.Offer.InvalidStatus)
                .When(x => !string.IsNullOrEmpty(x.Status));
        }
    }
}