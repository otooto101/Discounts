using Application.Interfaces;
using MediatR;

namespace Application.Features.Users.Commands.ToggleUserStatus
{
    public class ToggleUserStatusCommandHandler : IRequestHandler<ToggleUserStatusCommand>
    {
        private readonly IAuthService _authService;

        public ToggleUserStatusCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task Handle(ToggleUserStatusCommand request, CancellationToken ct)
        {
            await _authService.ToggleUserStatusAsync(request.IdentityId);
        }
    }
}
