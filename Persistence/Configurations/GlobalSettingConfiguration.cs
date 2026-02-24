using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Persistence.Configurations
{
    public class GlobalSettingConfiguration : IEntityTypeConfiguration<GlobalSetting>
    {
        public void Configure(EntityTypeBuilder<GlobalSetting> builder)
        {
            builder.ToTable("GlobalSettings");

            builder.HasKey(x => x.Id);

            // This ensures ID #1 always exists in the database.
            builder.HasData(new
            {
                Id = 1, // Always ID 1
                BookingDurationMinutes = 30, // Default: 30 mins
                MerchantEditPeriodHours = 24, // Default: 24 hours
                IsReservationCleanupActive = true,
                IsOfferExpirationActive = true
            });
        }
    }
}
