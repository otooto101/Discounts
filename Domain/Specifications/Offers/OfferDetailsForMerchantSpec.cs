using Domain.Entities;

namespace Domain.Specifications.Offers
{
    public class OfferDetailsForMerchantSpec : BaseSpecification<Offer>
    {
        public OfferDetailsForMerchantSpec(int offerId, int merchantId)
        {
            Criteria = o => o.OfferId == offerId && o.MerchantId == merchantId;

            AddInclude(o => o.Category);
            AddInclude(o => o.Inventory);

            ApplyNoTracking();
        }
    }
}
