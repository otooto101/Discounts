using Domain.Constants;

namespace Domain.Exceptions
{
    public class OfferExpiredException : DomainException
    {
        public OfferExpiredException(int offerId, DateTime expiryDate)
            : base(string.Format(DomainErrors.Offer.ExpiredTemplate, offerId, expiryDate)) { }
    }
}
