
namespace Application.Common.Dtos
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalMerchants { get; set; }
        public int TotalCustomers { get; set; }

        public int TotalOffers { get; set; }
        public int ApprovedOffers { get; set; }
        public int PendingOffers { get; set; }

        public IReadOnlyList<RecentOfferBriefDto> RecentOffers { get; set; } = new List<RecentOfferBriefDto>();
    }
}
