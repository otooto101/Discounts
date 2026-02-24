using Domain.Entities;

namespace Application.Interfaces.Caches
{
    public interface IGlobalSettingsCache
    {
        Task<GlobalSetting?> GetSettingsAsync();
        Task SetSettingsAsync(GlobalSetting settings);
        Task InvalidateAsync();
    }
}