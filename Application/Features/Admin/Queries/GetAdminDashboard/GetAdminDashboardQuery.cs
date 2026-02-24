using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Admin.Queries.GetAdminDashboard
{
    public record GetAdminDashboardQuery() : IRequest<AdminDashboardDto>;
}
