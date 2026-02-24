using Domain.Entities;

namespace Domain.Specifications.Offers
{
    public class OfferWithDetailsSpecification : BaseSpecification<Offer>
    {
        public OfferWithDetailsSpecification(int offerId)
        {
            Criteria = o => o.OfferId == offerId;

            AddInclude(o => o.Category);
            AddInclude(o => o.Merchant);
            AddInclude(o => o.Inventory);

            ApplyNoTracking();
        }
    }
}
