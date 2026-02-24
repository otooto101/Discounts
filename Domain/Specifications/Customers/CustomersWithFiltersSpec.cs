using Domain.Entities;

namespace Domain.Specifications.Customers
{
    public class CustomersWithFiltersSpec : BaseSpecification<Customer>
    {
        public CustomersWithFiltersSpec(string? searchTerm)
        {
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                Criteria = c => c.FullName.StartsWith(search);
            }

            ApplyOrderBy(c => c.FullName);
            ApplyNoTracking();
        }
    }
}
