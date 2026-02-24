using FluentValidation;

namespace Application.Features.Offers.Queries.GetActiveOffersDashboard
{
    public class GetActiveOffersDashboardQueryValidator : AbstractValidator<GetActiveOffersDashboardQuery>
    {
        public GetActiveOffersDashboardQueryValidator()
        {
            RuleFor(x => x.CategoryName)
                .MaximumLength(50)
                .When(x => !string.IsNullOrEmpty(x.CategoryName));
        }
    }
}