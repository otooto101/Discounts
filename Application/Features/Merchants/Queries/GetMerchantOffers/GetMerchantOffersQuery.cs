using Application.Common.Dtos;
using Application.Common.Models;
using MediatR;

namespace Application.Features.Merchants.Queries.GetMerchantOffers
{
    public record GetMerchantOffersQuery(
            int MerchantId,
            string? SearchTerm,
            string? Status,
            int PageNumber = 1,
            int PageSize = 10
        ) : IRequest<PaginatedList<MerchantOfferDto>>;
}
