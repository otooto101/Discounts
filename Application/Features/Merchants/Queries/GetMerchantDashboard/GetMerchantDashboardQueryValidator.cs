using FluentValidation;

namespace Application.Features.Merchants.Queries.GetMerchantDashboard
{
    public class GetMerchantDashboardQueryValidator : AbstractValidator<GetMerchantDashboardQuery>
    {
        public GetMerchantDashboardQueryValidator()
        {
            RuleFor(x => x.MerchantId)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}