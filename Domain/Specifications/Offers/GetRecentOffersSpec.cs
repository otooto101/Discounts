using Domain.Entities;

namespace Domain.Specifications.Offers
{
    public class GetRecentOffersSpec : BaseSpecification<Offer>
    {
        public GetRecentOffersSpec(int count)
        {
            AddInclude(o => o.Merchant);

            ApplyOrderByDescending(o => o.CreatedAt);

            ApplyPaging(0, count);

            ApplyNoTracking();
        }
    }
}
