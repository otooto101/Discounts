using Domain.Entities;

namespace Domain.Specifications.Offers
{
    public class OfferWithInventorySpec : BaseSpecification<Offer>
    {
        public OfferWithInventorySpec(int offerId)
        {
            Criteria = o => o.OfferId == offerId;

            AddInclude(o => o.Inventory);
        }
    }
}
