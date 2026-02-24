using MediatR;

namespace Application.Features.Users.Commands.Logout
{
    public record LogoutCommand() : IRequest;
}
