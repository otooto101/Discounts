using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Offers.Queries.GetOfferDetails
{
    public record GetOfferDetailsQuery(int Id) : IRequest<OfferDetailsDto>;
}
