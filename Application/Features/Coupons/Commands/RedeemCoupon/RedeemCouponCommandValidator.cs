using FluentValidation;

namespace Application.Features.Coupons.Commands.RedeemCoupon
{
    public class RedeemCouponCommandValidator : AbstractValidator<RedeemCouponCommand>
    {
        public RedeemCouponCommandValidator()
        {
            RuleFor(x => x.CouponId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.MerchantId)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}