using Domain.Entities;

namespace Domain.Specifications.Merchants
{
    public class MerchantsWithFiltersSpec : BaseSpecification<Merchant>
    {
        public MerchantsWithFiltersSpec(string? searchTerm)
        {
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim().ToLower();

                Criteria = m => m.CompanyName.ToLower().Contains(search) ||
                               m.ContactEmail.ToLower().Contains(search);
            }

            ApplyOrderBy(m => m.CompanyName);
            ApplyNoTracking();
        }
    }
}
