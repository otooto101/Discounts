using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces.Repositories;
using Domain.Models;
using Mapster;
using MediatR;

namespace Application.Features.Merchants.Queries.GetMerchantOffers
{
    public class GetMerchantOffersQueryHandler : IRequestHandler<GetMerchantOffersQuery, PaginatedList<MerchantOfferDto>>
    {
        private readonly IOfferRepository _offerRepository;

        public GetMerchantOffersQueryHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task<PaginatedList<MerchantOfferDto>> Handle(GetMerchantOffersQuery request, CancellationToken ct)
        {
            var searchParams = request.Adapt<OfferSearchParameters>();

            var result = await _offerRepository.SearchOffersAsync(searchParams, ct);

            var dtos = result.Items.Select(offer => offer.Adapt<MerchantOfferDto>()).ToList();

            return new PaginatedList<MerchantOfferDto>(
                dtos,
                result.TotalCount,
                request.PageNumber,
                request.PageSize);
        }
    }
}
