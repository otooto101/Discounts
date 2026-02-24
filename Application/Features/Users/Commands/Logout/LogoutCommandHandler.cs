using Application.Interfaces;
using MediatR;

namespace Application.Features.Users.Commands.Logout
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
    {
        private readonly IAuthService _authService;

        public LogoutCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task Handle(LogoutCommand request, CancellationToken ct)
        {
            await _authService.LogoutAsync();
        }
    }
}
