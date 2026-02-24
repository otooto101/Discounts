using MediatR;

namespace Application.Features.Offers.Commands.EndOfferEarly
{
    public record EndOfferEarlyCommand(int OfferId, int MerchantId) : IRequest;
}
