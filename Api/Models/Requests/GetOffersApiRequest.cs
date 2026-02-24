using Application.Features.Offers.Queries.GetPaginatedOffers;

namespace Api.Models.Requests
{
    public record GetOffersApiRequest(
            string? SearchTerm,
            int? CategoryId,
            decimal? MinPrice,
            decimal? MaxPrice,
            int PageNumber = 1,
            int PageSize = 12)
    {
        public GetOffersQuery ToQuery(int? merchantId = null)
        {
            return new GetOffersQuery
            {
                SearchTerm = SearchTerm,
                CategoryId = CategoryId,
                MinPrice = MinPrice,
                MaxPrice = MaxPrice,
                PageNumber = PageNumber,
                PageSize = PageSize,
                MerchantId = merchantId
            };
        }
    }
}
