namespace Application.Common.Dtos
{
    public class CouponVerificationDto
    {
        public string Code { get; set; }
        public string Status { get; set; }
        public string OfferTitle { get; set; }
        public string OfferImageUrl { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public bool IsRedeemable { get; set; }
        public string Message { get; set; }
    }
}
