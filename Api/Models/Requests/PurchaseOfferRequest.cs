namespace Api.Models.Requests
{
    public record PurchaseOfferRequest(
            string CardName,
            string CardNumber,
            string ExpiryDate,
            string Cvc
        );
}
