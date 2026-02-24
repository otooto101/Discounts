using Domain.Constants;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Merchant
    {
        public int MerchantId { get; private set; }
        public string IdentityId { get; private set; }
        public string CompanyName { get; private set; }
        public string ContactEmail { get; private set; }
        public bool IsActive { get; private set; }

        public virtual ICollection<Offer> Offers { get; private set; } = new List<Offer>();

        private Merchant() { }

        public Merchant(string identityId, string companyName, string contactEmail)
        {
            if (string.IsNullOrWhiteSpace(identityId))
                throw new DomainValidationException(DomainErrors.Merchant.IdentityRequired);

            if (string.IsNullOrWhiteSpace(companyName))
                throw new DomainValidationException(DomainErrors.Merchant.CompanyNameRequired);

            if (string.IsNullOrWhiteSpace(contactEmail))
                throw new DomainValidationException(DomainErrors.Merchant.EmailRequired);

            IdentityId = identityId;
            CompanyName = companyName;
            ContactEmail = contactEmail;
            IsActive = true;
        }

        public void UpdateInfo(string companyName, string contactEmail)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new DomainValidationException(DomainErrors.Merchant.CompanyNameRequired);

            CompanyName = companyName;
            ContactEmail = contactEmail;
        }
    }
}