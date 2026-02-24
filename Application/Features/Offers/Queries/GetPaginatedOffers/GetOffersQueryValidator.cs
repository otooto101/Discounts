using FluentValidation;

namespace Application.Features.Offers.Queries.GetPaginatedOffers
{
    public class GetOffersQueryValidator : AbstractValidator<GetOffersQuery>
    {
        public GetOffersQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPrice.HasValue);

            RuleFor(x => x.MaxPrice)
                .GreaterThan(0)
                .GreaterThanOrEqualTo(x => x.MinPrice!.Value)
                .When(x => x.MaxPrice.HasValue && x.MinPrice.HasValue);

            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .When(x => x.CategoryId.HasValue);

            RuleFor(x => x.MerchantId)
                .GreaterThan(0)
                .When(x => x.MerchantId.HasValue);

            RuleFor(x => x.SearchTerm)
                .MaximumLength(50)
                .When(x => !string.IsNullOrEmpty(x.SearchTerm));
        }
    }
}