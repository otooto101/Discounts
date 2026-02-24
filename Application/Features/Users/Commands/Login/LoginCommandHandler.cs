using Application.Interfaces;
using Domain.Constants;
using Domain.Enums;
using Domain.Exceptions;
using MediatR;
using System.Security.Authentication;

namespace Application.Features.Users.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, UserRole>
    {
        private readonly IAuthService _authService;

        public LoginCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<UserRole> Handle(LoginCommand request, CancellationToken ct)
        {
            var role = await _authService.LoginAsync(request.Email, request.Password, request.RememberMe);

            if (!role.HasValue)
            {
                throw new AuthenticationException(DomainErrors.Auth.InvalidCredentials);
            }

            return role.Value;
        }
    }
}
