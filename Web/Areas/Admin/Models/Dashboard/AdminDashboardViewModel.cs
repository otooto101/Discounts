namespace Web.Areas.Admin.Models
{
    public class AdminDashboardViewModel
    {
        public UserStatsViewModel UserStats { get; set; } = new();
        public OfferStatsViewModel OfferStats { get; set; } = new();
        public IReadOnlyList<RecentOfferViewModel> RecentOffers { get; set; } = new List<RecentOfferViewModel>();
    }
}
