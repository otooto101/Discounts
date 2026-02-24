using MediatR;

namespace Application.Features.Offers.Commands.DeleteOffer
{
    public record DeleteOfferCommand(int OfferId, int MerchantId) : IRequest;
}
