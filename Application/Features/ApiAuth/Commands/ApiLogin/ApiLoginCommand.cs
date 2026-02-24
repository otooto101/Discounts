using Application.Common.Dtos.User;
using MediatR;

namespace Application.Features.ApiAuth.Commands.ApiLogin
{
    public record ApiLoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;
}
