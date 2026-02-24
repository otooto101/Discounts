using Domain.Entities;
using Domain.Specifications.Coupons.SpecParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications.Coupons
{
    public class MerchantSalesSpecification : BaseSpecification<Coupon>
    {
        public MerchantSalesSpecification(SalesHistorySpecParams specParams)
        {
            Criteria = c =>
                c.Offer.MerchantId == specParams.MerchantId &&
                (string.IsNullOrEmpty(specParams.CouponCode) || c.Code.StartsWith(specParams.CouponCode)) &&
                (!specParams.StartDate.HasValue || c.PurchasedAt >= specParams.StartDate) &&
                (!specParams.EndDate.HasValue || c.PurchasedAt <= specParams.EndDate);

            AddInclude(c => c.Offer);
            AddInclude(c => c.Customer);

            ApplyOrderByDescending(c => c.PurchasedAt);
        }
    }
}
