using FluentValidation;

namespace Application.Features.Merchants.Queries.GetPagedMerchants
{
    public class GetPagedMerchantsQueryValidator : AbstractValidator<GetPagedMerchantsQuery>
    {
        public GetPagedMerchantsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.SearchTerm)
                .MaximumLength(50)
                .When(x => !string.IsNullOrEmpty(x.SearchTerm));
        }
    }
}