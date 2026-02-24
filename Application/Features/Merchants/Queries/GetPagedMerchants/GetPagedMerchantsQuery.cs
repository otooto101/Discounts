using Application.Common.Dtos;
using Application.Common.Models;
using MediatR;

namespace Application.Features.Merchants.Queries.GetPagedMerchants
{
    public record GetPagedMerchantsQuery(
        string? SearchTerm = null,
        int PageNumber = 1,
        int PageSize = 10
    ) : IRequest<PaginatedList<MerchantLookupDto>>;
}
