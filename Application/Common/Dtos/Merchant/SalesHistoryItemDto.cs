namespace Application.Common.Dtos
{
    public class SalesHistoryItemDto
    {
        public string CouponId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string DiscountTitle { get; set; } = string.Empty;
        public string CouponCode { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
