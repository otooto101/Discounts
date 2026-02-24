using MediatR;

namespace Application.Features.Offers.Commands.PurchaseOffer
{
    public record PurchaseOfferCommand(
            int OfferId,
            int CustomerId,
            string CardName,
            string CardNumber,
            string ExpiryDate,
            string Cvc
        ) : IRequest<string>;
}
