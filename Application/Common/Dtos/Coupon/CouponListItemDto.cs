using Domain.Enums;

namespace Application.Common.Dtos
{
    public class CouponListItemDto
    {
        public String CouponId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string OfferTitle { get; set; } = string.Empty;
        public DateTime PurchasedAt { get; set; }
        public DateTime ExpiryDate { get; set; }
        public CouponStatus Status { get; set; }
    }
}
