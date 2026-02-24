using Domain.Constants;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Customer
    {
        public int CustomerId { get; private set; }
        public string IdentityId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string FullName { get; private set; }
        private Customer() { }

        public Customer(string identityId, string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(identityId))
                throw new DomainValidationException(DomainErrors.Customer.IdentityRequired);

            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainValidationException(DomainErrors.Customer.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainValidationException(DomainErrors.Customer.LastNameRequired);

            IdentityId = identityId;
            FirstName = firstName;
            LastName = lastName;
        }

        public void UpdateProfile(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainValidationException(DomainErrors.Customer.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainValidationException(DomainErrors.Customer.LastNameRequired);

            FirstName = firstName;
            LastName = lastName;
        }
    }
}