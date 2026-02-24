using Domain.Enums;

namespace Application.Common.Dtos
{
    public class CouponDetailsDto
    {
        public string CouponId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string OfferTitle { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public decimal PricePaid { get; set; }
        public DateTime PurchasedAt { get; set; }
        public DateTime ExpiryDate { get; set; }
        public CouponStatus Status { get; set; }
        public string? ImageUrl { get; set; }
    }
}
