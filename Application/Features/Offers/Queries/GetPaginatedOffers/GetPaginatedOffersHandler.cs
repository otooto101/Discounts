using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces.Repositories;
using Domain.Models;
using Mapster;
using MediatR;

namespace Application.Features.Offers.Queries.GetPaginatedOffers
{
    public class GetOffersHandler : IRequestHandler<GetOffersQuery, PaginatedList<OfferDto>>
    {
        private readonly IOfferRepository _offerRepository;

        public GetOffersHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task<PaginatedList<OfferDto>> Handle(GetOffersQuery request, CancellationToken ct)
        {
            var domainParams = request.Adapt<OfferSearchParameters>();

            var pagedResult = await _offerRepository.SearchOffersAsync(domainParams, ct);

            var dtos = pagedResult.Items.Adapt<IReadOnlyList<OfferDto>>();

            return new PaginatedList<OfferDto>(
                dtos,
                pagedResult.TotalCount,
                request.PageNumber,
                request.PageSize);
        }
    }
}