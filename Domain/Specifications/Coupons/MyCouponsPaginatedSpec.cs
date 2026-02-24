using Domain.Entities;
using Domain.Enums;


namespace Domain.Specifications.Coupons
{
    public class MyCouponsPaginatedSpec : BaseSpecification<Coupon>
    {
        public MyCouponsPaginatedSpec(int customerId, CouponStatus tab, int skip, int take)
        {
            var now = DateTime.UtcNow;

            if (tab == CouponStatus.Redeemed)
            {
                Criteria = c => c.CustomerId == customerId && c.Status == CouponStatus.Redeemed;
            }
            else if (tab == CouponStatus.Expired)
            {
                Criteria = c => c.CustomerId == customerId &&
                    (c.Status == CouponStatus.Expired || (c.Status == CouponStatus.Active && c.Offer.EndDate < now));
            }
            else
            {
                Criteria = c => c.CustomerId == customerId && c.Status == CouponStatus.Active && c.Offer.EndDate >= now;
            }

            AddInclude(c => c.Offer);
            ApplyOrderByDescending(c => c.PurchasedAt);
            ApplyPaging(skip, take);
            ApplyNoTracking();
        }
    }
}
