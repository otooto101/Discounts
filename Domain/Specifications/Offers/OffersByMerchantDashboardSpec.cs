using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications.Offers
{
    public class OffersByMerchantDashboardSpec : BaseSpecification<Offer>
    {
        public OffersByMerchantDashboardSpec(int merchantId)
        {
            Criteria = o => o.MerchantId == merchantId;

            AddInclude(o => o.Inventory);

            ApplyOrderByDescending(o => o.StartDate);

            ApplyNoTracking();
        }
    }
}
