using Application.Features.Merchants.Queries.GetMerchantOffers;

namespace Api.Models.Requests
{
    public record GetMerchantOffersRequest(
        string? SearchTerm,
        string? Status,
        int PageNumber = 1,
        int PageSize = 10)
    {
        public GetMerchantOffersQuery ToQuery(int merchantId)
        {
            return new GetMerchantOffersQuery(
                merchantId,
                SearchTerm,
                Status,
                PageNumber,
                PageSize
            );
        }
    }
}