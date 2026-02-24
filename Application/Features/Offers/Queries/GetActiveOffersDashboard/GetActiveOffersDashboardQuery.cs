using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Offers.Queries.GetActiveOffersDashboard
{
    public record GetActiveOffersDashboardQuery(string? CategoryName) : IRequest<ActiveOffersDashboardDto>;
}