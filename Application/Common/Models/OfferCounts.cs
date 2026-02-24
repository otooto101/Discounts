namespace Application.Common.Models
{
    public class OfferCounts
    {
        public int Approved { get; init; }
        public int Pending { get; init; }
        public int Rejected { get; init; }
        public int Total => Approved + Pending + Rejected;
    }
}
