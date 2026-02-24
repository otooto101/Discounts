using Domain.Entities;

namespace Domain.Specifications.Customers
{
    public class CustomerByIdentityIdSpec : BaseSpecification<Customer>
    {
        public CustomerByIdentityIdSpec(string identityId)
        {
            Criteria = c => c.IdentityId == identityId;
        }
    }
}
