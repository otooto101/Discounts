using Domain.Entities;
using Domain.Enums;


namespace Domain.Specifications.Offers
{
    public class ActiveOffersForDashboardSpecification : BaseSpecification<Offer>
    {
        public ActiveOffersForDashboardSpecification(string? categoryName)
        {
            if (!string.IsNullOrWhiteSpace(categoryName) && categoryName != "All Categories")
            {
                Criteria = o => o.Status == OfferStatus.Active
                             && o.Inventory != null
                             && o.Inventory.AvailableCouponsCount > 0
                             && o.Category.Name == categoryName;
            }
            else
            {
                Criteria = o => o.Status == OfferStatus.Active
                             && o.Inventory != null
                             && o.Inventory.AvailableCouponsCount > 0;
            }

            AddInclude(o => o.Category);
            AddInclude(o => o.Inventory);

            ApplyOrderByDescending(o => o.CreatedAt);

            ApplyPaging(0, 6);

            ApplyNoTracking();
        }
    }
}
