namespace Application.Common.Dtos
{
    public class MerchantStatsDto
    {
        public int TotalOffers { get; set; }
        public int ActiveOffers { get; set; }
        public int PendingOffers { get; set; }
        public int RejectedOffers { get; set; }
    }
}
