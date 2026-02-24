namespace Domain.Specifications.Coupons.SpecParams
{
    public class SalesHistorySpecParams
    {
        public int MerchantId { get; set; }
        public string? CouponCode { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
