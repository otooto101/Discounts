using MediatR;

namespace Application.Features.Admin.Commands.ApproveOffer
{
    public record ApproveOfferCommand(int OfferId) : IRequest;
}
