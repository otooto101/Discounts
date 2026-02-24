using Application.Common.Dtos;
using Application.Common.Models;
using Domain.Enums;
using MediatR;

namespace Application.Features.Admin.Queries.GetOffers
{
    public record GetAdminOffersQuery(
                string? SearchTerm = null,
                OfferStatus? Status = null,
                int PageNumber = 1,
                int PageSize = 10
            ) : IRequest<PaginatedList<AdminOfferListItemDto>>;
}
