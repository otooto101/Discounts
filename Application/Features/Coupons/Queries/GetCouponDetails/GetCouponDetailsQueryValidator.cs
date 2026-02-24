using FluentValidation;

namespace Application.Features.Coupons.Queries.GetCouponDetails
{
    public class GetCouponDetailsQueryValidator : AbstractValidator<GetCouponDetailsQuery>
    {
        public GetCouponDetailsQueryValidator()
        {
            RuleFor(x => x.CouponId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}