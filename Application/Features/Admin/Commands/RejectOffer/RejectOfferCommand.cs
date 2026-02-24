using MediatR;

namespace Application.Features.Admin.Commands.RejectOffer
{
    public record RejectOfferCommand(int OfferId, string Reason) : IRequest;
}
