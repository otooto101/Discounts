using Domain.Entities;

namespace Domain.Specifications.Offers
{
    public class OffersWithInventoriesByIdsSpec : BaseSpecification<Offer>
    {
        public OffersWithInventoriesByIdsSpec(IEnumerable<int> offerIds)
        {
            Criteria = o => offerIds.Contains(o.OfferId);

            AddInclude(o => o.Inventory);
        }
    }
}
