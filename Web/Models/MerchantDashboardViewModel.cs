using Application.Common.Dtos;

namespace Web.Models
{
    public class MerchantDashboardViewModel
    {
        public MerchantStatsDto Stats { get; set; }
        public List<RecentOfferDto> RecentOffers { get; set; }
    }
}
