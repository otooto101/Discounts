using Domain.Enums;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<UserRole?> LoginAsync(string email, string password, bool rememberMe);
        Task LogoutAsync();
        Task<string> RegisterUserAsync(string email, string password, UserRole role);
        Task UpdatePasswordAsync(string identityId, string newPassword);
        Task<bool> ToggleUserStatusAsync(string identityId);
        Task UpdateEmailAsync(string identityId, string newEmail);
    }
}
