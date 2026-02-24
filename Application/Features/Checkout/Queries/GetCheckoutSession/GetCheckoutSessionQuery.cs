using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Checkout.Queries.GetCheckoutSession
{
    public record GetCheckoutSessionQuery(int OfferId, int CustomerId) : IRequest<CheckoutSessionDto>;
}
