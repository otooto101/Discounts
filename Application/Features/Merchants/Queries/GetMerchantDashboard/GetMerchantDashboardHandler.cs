using Application.Common.Dtos;
using Application.Features.Merchants.Queries.GetMerchantDashboard;
using Application.Interfaces.Repositories;
using Domain.Enums;
using Domain.Specifications.Offers;
using Mapster;
using MediatR;

namespace Application.Features.Merchants.Queries.GetMerchantDashboard
{
    public class GetMerchantDashboardHandler : IRequestHandler<GetMerchantDashboardQuery, MerchantDashboardDto>
    {
        private readonly IOfferRepository _offerRepository;

        public GetMerchantDashboardHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task<MerchantDashboardDto> Handle(GetMerchantDashboardQuery request, CancellationToken ct)
        {
            var spec = new OffersByMerchantDashboardSpec(request.MerchantId);
            var offers = await _offerRepository.ListAsync(spec, ct);

            var now = DateTime.UtcNow;

            return new MerchantDashboardDto
            {
                TotalOffers = offers.Count,
                ActiveOffers = offers.Count(o => o.Status == OfferStatus.Active && o.EndDate > now), // here i calculate in memory cuz one merchant rarely could have more offers 100 maximum
                ExpiredOffers = offers.Count(o => o.Status == OfferStatus.Expired || o.EndDate <= now),
                PendingOffers = offers.Count(o => o.Status == OfferStatus.Pending && o.EndDate > now),
                RejectedOffers = offers.Count(o => o.Status == OfferStatus.Rejected && o.EndDate > now),

                RecentOffers = offers.Take(5).Adapt<List<MerchantRecentOfferDto>>()
            };
        }
    }
}