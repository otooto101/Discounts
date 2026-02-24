using Domain.Constants;

namespace Domain.Exceptions
{
    public class InvalidOfferStatusException : DomainException
    {
        public InvalidOfferStatusException(string currentStatus, string targetAction)
            : base(string.Format(DomainErrors.Offer.InvalidStatusTemplate, targetAction, currentStatus)) { }
    }
}
