using Domain.Enums;

namespace Domain.Specifications.Offers.SpecParams
{
    public class OfferSpecParams
    {
        public int? MerchantId { get; set; }

        // 2. Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string? SearchTitle { get; set; }
        public OfferStatus? Status { get; set; }
        public string? SearchMerchantName { get; set; }

        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public OfferSortOption SortBy { get; set; } = OfferSortOption.Newest;
    }
}