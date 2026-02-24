using Application.Common.Dtos.User;
using Application.Interfaces;
using MediatR;

namespace Application.Features.ApiAuth.Commands.ApiLogin
{
    public class ApiLoginCommandHandler : IRequestHandler<ApiLoginCommand, AuthResponseDto>
    {
        private readonly IApiAuthService _apiAuthService;

        public ApiLoginCommandHandler(IApiAuthService apiAuthService)
        {
            _apiAuthService = apiAuthService;
        }

        public async Task<AuthResponseDto> Handle(ApiLoginCommand request, CancellationToken ct)
        {
            return await _apiAuthService.LoginAsync(request.Email, request.Password);
        }
    }
}