using Application.Common.Models;
using Domain.Entities;
using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface IOfferRepository : IRepository<Offer>
    {
        Task<OfferCounts> GetCountByStatusAsync(ISpecification<Offer> spec, CancellationToken ct);
        Task<PaginatedList<Offer>> SearchOffersAsync(OfferSearchParameters searchParams, CancellationToken ct);
        Task SoftDeleteAsync(int offerId, CancellationToken ct);
        Task EndEarlyAsync(int offerId, CancellationToken ct);
    }
}
