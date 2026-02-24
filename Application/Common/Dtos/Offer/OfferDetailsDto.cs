namespace Application.Common.Dtos
{
    public record OfferDetailsDto(
            string OfferId,
            string Title,
            string Description,
            string? ImageUrl,
            decimal OriginalPrice,
            decimal DiscountedPrice,
            string CategoryName,
            string MerchantName,
            int AvailableCoupons,
            DateTime EndDate
        )
    {
        public int DiscountPercentage => OriginalPrice > 0
            ? (int)Math.Round((OriginalPrice - DiscountedPrice) / OriginalPrice * 100)
            : 0;
    }
}
