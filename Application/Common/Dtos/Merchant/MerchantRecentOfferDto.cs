using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Dtos
{
    public record MerchantRecentOfferDto
    {
        public string OfferId { get; init; }
        public string Title { get; init; } = string.Empty;
        public decimal DiscountedPrice { get; init; }
        public int AvailableStock { get; init; }
        public int TotalStock { get; init; }
        public OfferStatus Status { get; init; }
        public DateTime Date { get; init; }
        public DateTime EndDate { get; init; }
        public string ImageFile { get; init; } = string.Empty;
    }
}
