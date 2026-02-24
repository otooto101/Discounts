using Domain.Entities;

namespace Domain.Specifications.Coupons
{
    public class CouponWithOfferByIdSpecification : BaseSpecification<Coupon>
    {
        public CouponWithOfferByIdSpecification(int couponId, int merchantId)
        {
            Criteria = c => c.CouponId == couponId && c.Offer.MerchantId == merchantId;

            AddInclude(c => c.Offer);
        }
    }
}
