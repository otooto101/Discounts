using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");
            builder.HasKey(x => x.Id);

            builder.HasIndex(nameof(Reservation.OfferId), nameof(Reservation.ExpiresAt));

            builder.HasIndex(x => x.ExpiresAt);

            // --- Offer Relationship ---
            builder.HasOne(x => x.Offer)
                .WithMany()
                .HasForeignKey(x => x.OfferId)
                // CHANGED TO CASCADE: 
                // If Merchant deletes the Offer, the Reservation is cancelled immediately.
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(x => !EF.Property<bool>(x.Offer, "IsDeleted"));

            // --- Customer Relationship ---
            builder.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
