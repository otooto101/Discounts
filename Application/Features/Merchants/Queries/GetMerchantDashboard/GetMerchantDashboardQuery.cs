using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Merchants.Queries.GetMerchantDashboard
{
    public record GetMerchantDashboardQuery(int MerchantId) : IRequest<MerchantDashboardDto>;
}
