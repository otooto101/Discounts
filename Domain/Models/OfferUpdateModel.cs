
namespace Domain.Models
{
    public record OfferUpdateModel
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal OriginalPrice { get; init; }
        public decimal DiscountedPrice { get; init; }
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public int CategoryId { get; init; }
        public int Stock { get; init; }
        public string? ImageFileName { get; init; }
    }
}
