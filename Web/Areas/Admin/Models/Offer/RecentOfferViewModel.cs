using Domain.Enums;

namespace Web.Areas.Admin.Models
{
    public class RecentOfferViewModel
    {
        public string OfferId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public OfferStatus Status { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
