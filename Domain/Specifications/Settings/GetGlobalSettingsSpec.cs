using Domain.Entities;

namespace Domain.Specifications.Settings
{
    public class GetGlobalSettingsSpec : BaseSpecification<GlobalSetting>
    {
        public GetGlobalSettingsSpec()
        {
            ApplyOrderBy(s => s.Id);
        }
    }
}
