namespace Api.Models.Requests
{
    public record CreateOfferRequest(
                string Title,
                string Description,
                decimal OriginalPrice,
                decimal DiscountedPrice,
                int Stock,
                DateTime StartDate,
                DateTime EndDate,
                int CategoryId,
                string ImageBase64
            );
}
