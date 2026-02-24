using Domain.Enums;

namespace Application.Common.Dtos
{
    public record OfferDto
    {
        // Core Info
        public string OfferId { get; init; }
        public string Title { get; init; }
        public string Description { get; init; }
        public string? ImageFile { get; init; }

        // Pricing
        public decimal OriginalPrice { get; init; }
        public decimal DiscountedPrice { get; init; }

        // Dates
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public DateTime CreatedAt { get; init; }

        // Status
        public OfferStatus Status { get; init; }
        public string? RejectionReason { get; init; }

        // Foreign Keys
        public int CategoryId { get; init; }
        public int MerchantId { get; init; }

        public string CategoryName { get; init; }

        public int InitialStock { get; init; }
        public int AvailableCouponsCount { get; init; }

        public decimal DiscountPercentage => OriginalPrice > 0
            ? Math.Round((1m - (DiscountedPrice / OriginalPrice)) * 100m)
            : 0m;

        public string ImageUrl { get; init; } = null!;
    }
}