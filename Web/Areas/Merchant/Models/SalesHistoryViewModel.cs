using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Merchants.Queries.GetSalesHistory;

namespace Web.Areas.Merchant.Models
{
    public class SalesHistoryViewModel
    {
        public PaginatedList<SalesHistoryItemDto> Sales { get; set; } = null!;
        public GetSalesHistoryQuery Filters { get; set; } = null!;
    }
}
