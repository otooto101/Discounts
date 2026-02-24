using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class OfferInventoryConfiguration : IEntityTypeConfiguration<OfferInventory>
    {
        public void Configure(EntityTypeBuilder<OfferInventory> builder)
        {
            builder.ToTable("OfferInventories");
            builder.HasKey(x => x.OfferId);

            builder.Property(x => x.OfferId)
                .ValueGeneratedNever();

            builder.Property<bool>("IsDeleted").HasDefaultValue(false);

            builder.HasQueryFilter(x => !EF.Property<bool>(x, "IsDeleted"));

            builder.HasIndex("IsDeleted", nameof(OfferInventory.AvailableCouponsCount))
                   .HasFilter("[IsDeleted] = 0 AND [AvailableCouponsCount] > 0");
        }
    }
}