using Domain.Enums;


namespace Domain.Models
{
    public record OfferSearchParameters(
        string? SearchTerm = null,
        int? CategoryId = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null,
        OfferSortOption SortBy = OfferSortOption.Newest,
        int PageNumber = 1,
        int PageSize = 12,

        int? MerchantId = null,
        OfferStatus? Status = null,
        bool IncludeExpired = false 
    );
}
