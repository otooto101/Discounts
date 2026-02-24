using Domain.Entities;

namespace Domain.Specifications.Offers
{
    public class ReservationByCustomerAndOfferSpec : BaseSpecification<Reservation>
    {
        public ReservationByCustomerAndOfferSpec(int customerId, int offerId)
        {
            Criteria = r => r.CustomerId == customerId && r.OfferId == offerId;
        }
    }
}
