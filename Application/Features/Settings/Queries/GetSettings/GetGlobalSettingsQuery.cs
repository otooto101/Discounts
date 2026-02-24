using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Settings.Queries.GetSettings
{
    public record GetGlobalSettingsQuery() : IRequest<GlobalSettingsDto>;
}
