using Domain.Enums;

namespace Web.Areas.Admin.Models
{
    public class AdminOfferDetailsViewModel
    {
        public string OfferId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public OfferStatus Status { get; set; }
        public string? RejectionReason { get; set; }

        public string MerchantName { get; set; } = string.Empty;
        public string MerchantEmail { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        public int TotalStock { get; set; }
        public int AvailableStock { get; set; }
        public RejectOfferInputModel RejectInput { get; set; } = new();
    }
}
