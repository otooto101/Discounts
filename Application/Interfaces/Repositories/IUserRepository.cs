using Application.Common.Dtos;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<UserStatisticsDto> GetUserStatisticsAsync(CancellationToken ct = default);
        Task<string> CreateUserAsync(CreateUserDetails details, CancellationToken ct = default);
        Task<bool> ToggleUserStatusAsync(string userId, CancellationToken ct = default);
        Task<IEnumerable<UserBriefDto>> GetUsersBriefAsync(IEnumerable<string> identityIds, CancellationToken ct = default);
    }
}
