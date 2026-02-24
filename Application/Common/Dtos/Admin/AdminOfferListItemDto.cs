using Domain.Enums;

namespace Application.Common.Dtos
{
    public class AdminOfferListItemDto
    {
        public string OfferId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal DiscountedPrice { get; set; }
        public OfferStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
