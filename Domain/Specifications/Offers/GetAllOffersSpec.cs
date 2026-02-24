using Domain.Entities;

namespace Domain.Specifications.Offers
{
    public class GetAllOffersSpec : BaseSpecification<Offer>
    {
        public GetAllOffersSpec()
        {
            ApplyNoTracking();
        }
    }
}
