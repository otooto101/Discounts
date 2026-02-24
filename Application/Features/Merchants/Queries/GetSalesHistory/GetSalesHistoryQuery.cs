using Application.Common.Dtos;
using Application.Common.Models;
using MediatR;

namespace Application.Features.Merchants.Queries.GetSalesHistory
{
    public record GetSalesHistoryQuery(
            int MerchantId,
            string? CouponCode,
            DateTime? StartDate,
            DateTime? EndDate,
            int PageNumber = 1,
            int PageSize = 10
        ) : IRequest<PaginatedList<SalesHistoryItemDto>>;
}
