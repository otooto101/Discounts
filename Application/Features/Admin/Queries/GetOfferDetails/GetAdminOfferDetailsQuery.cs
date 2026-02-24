using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Admin.Queries.GetOfferDetails
{
    public record GetAdminOfferDetailsQuery(int OfferId) : IRequest<AdminOfferDetailsDto>;
}
