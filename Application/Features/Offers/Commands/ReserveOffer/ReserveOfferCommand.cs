using MediatR;

namespace Application.Features.Offers.Commands.ReserveOffer
{
    public record ReserveOfferCommand(int OfferId, int CustomerId) : IRequest<string>;
}
