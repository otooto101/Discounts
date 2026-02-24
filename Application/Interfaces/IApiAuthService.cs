using Application.Common.Dtos.User;

namespace Application.Interfaces
{
    public interface IApiAuthService
    {
        Task<AuthResponseDto> LoginAsync(string email, string password);
    }
}
