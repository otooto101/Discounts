using MediatR;

namespace Application.Features.Users.Commands.ToggleUserStatus
{
    public record ToggleUserStatusCommand(string IdentityId) : IRequest;
}
