using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Dtos
{
    public record MerchantDashboardDto
    {
        public int TotalOffers { get; init; }
        public int ActiveOffers { get; init; }
        public int PendingOffers { get; init; }
        public int RejectedOffers { get; init; }
        public int ExpiredOffers { get; init; }

        public List<MerchantRecentOfferDto> RecentOffers { get; init; } = new();
    }
}
