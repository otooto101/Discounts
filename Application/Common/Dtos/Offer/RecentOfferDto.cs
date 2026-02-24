namespace Application.Common.Dtos
{
    public class RecentOfferDto
    {
        public int OfferId { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int AvailableCoupons { get; set; }
        public int TotalCoupons { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
