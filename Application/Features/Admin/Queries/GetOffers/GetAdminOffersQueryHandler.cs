using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces.Repositories;
using Domain.Models;
using Mapster;
using MediatR;

namespace Application.Features.Admin.Queries.GetOffers
{
    public class GetAdminOffersQueryHandler : IRequestHandler<GetAdminOffersQuery, PaginatedList<AdminOfferListItemDto>>
    {
        private readonly IOfferRepository _offerRepository;

        public GetAdminOffersQueryHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task<PaginatedList<AdminOfferListItemDto>> Handle(GetAdminOffersQuery request, CancellationToken ct)
        {
            var searchParams = request.Adapt<OfferSearchParameters>();
            searchParams = searchParams with { MerchantId = null, IncludeExpired = true };

            var result = await _offerRepository.SearchOffersAsync(searchParams, ct);

            var dtos = result.Items.Select(offer => offer.Adapt<AdminOfferListItemDto>()).ToList();

            return new PaginatedList<AdminOfferListItemDto>(
                dtos,
                result.TotalCount,
                request.PageNumber,
                request.PageSize);
        }
    }
}
