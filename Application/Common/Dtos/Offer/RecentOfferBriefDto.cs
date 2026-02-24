
using Domain.Enums;

namespace Application.Common.Dtos
{
    public class RecentOfferBriefDto
    {
        public string OfferId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string MerchantCompanyName { get; set; } = string.Empty;
        public OfferStatus Status { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
