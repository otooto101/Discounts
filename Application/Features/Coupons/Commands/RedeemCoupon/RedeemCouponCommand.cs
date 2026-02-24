using MediatR;

namespace Application.Features.Coupons.Commands.RedeemCoupon
{
    public record RedeemCouponCommand(int CouponId, int MerchantId) : IRequest<bool>;
}
