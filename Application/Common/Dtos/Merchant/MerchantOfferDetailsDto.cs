using Domain.Enums;

namespace Application.Common.Dtos
{
    public record MerchantOfferDetailsDto
    {
        public string OfferId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? ImageFile { get; init; }
        public decimal OriginalPrice { get; init; }
        public decimal DiscountedPrice { get; init; }
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public DateTime CreatedAt { get; init; }
        public OfferStatus Status { get; init; }
        public string? RejectionReason { get; init; }
        public string CategoryName { get; init; } = string.Empty;
        public int InitialCouponsCount { get; init; }
        public int AvailableCouponsCount { get; init; }
        public int SoldCouponsCount => InitialCouponsCount - AvailableCouponsCount;

        public bool IsExpired => Status == OfferStatus.Expired || EndDate <= DateTime.UtcNow;
    }
}
