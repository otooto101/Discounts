using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.Login
{
    public record LoginCommand(string Email, string Password, bool RememberMe) : IRequest<UserRole>;
}
