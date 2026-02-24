using Application.Features.Merchants.Queries.GetSalesHistory;

namespace Api.Models.Requests
{
    public record GetSalesHistoryRequest(
        string? CouponCode,
        DateTime? StartDate,
        DateTime? EndDate,
        int PageNumber = 1,
        int PageSize = 10)
    {
        public GetSalesHistoryQuery ToQuery(int merchantId)
        {
            return new GetSalesHistoryQuery(
                merchantId,
                CouponCode,
                StartDate,
                EndDate,
                PageNumber,
                PageSize
            );
        }
    }
}