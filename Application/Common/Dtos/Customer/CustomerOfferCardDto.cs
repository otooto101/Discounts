namespace Application.Common.Dtos
{
    public record CustomerOfferCardDto(
        string OfferId,
        string CategoryName,
        string Title,
        string Description,
        string? ImageUrl,
        decimal OriginalPrice,
        decimal DiscountedPrice,
        int AvailableCoupons)
    {
        public int DiscountPercentage => OriginalPrice > 0
            ? (int)Math.Round((OriginalPrice - DiscountedPrice) / OriginalPrice * 100)
            : 0;
    }
}
