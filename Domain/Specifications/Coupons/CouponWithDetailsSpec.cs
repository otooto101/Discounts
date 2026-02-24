using Domain.Entities;


namespace Domain.Specifications.Coupons
{
    public class CouponWithDetailsSpec : BaseSpecification<Coupon>
    {
        public CouponWithDetailsSpec(int couponId, int customerId)
        {
            Criteria = c => c.CouponId == couponId && c.CustomerId == customerId;

            AddInclude(c => c.Offer);

            AddInclude(c => c.Offer.Merchant);
        }
    }
}
