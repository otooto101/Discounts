using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class GlobalSettingsRepository : BaseRepository<GlobalSetting, DiscountsDbContext>, IGlobalSettingsRepository
    {
        public GlobalSettingsRepository(DiscountsDbContext context) : base(context)
        {
        }
    }
}
