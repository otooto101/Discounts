using Domain.Entities;

namespace Domain.Specifications.Merchants
{
    public class MerchantByIdentityIdSpec : BaseSpecification<Merchant>
    {
        public MerchantByIdentityIdSpec(string identityId)
        {
            Criteria = m => m.IdentityId == identityId;
        }
    }
}
