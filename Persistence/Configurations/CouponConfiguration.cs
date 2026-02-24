using Domain.Entities;
using Domain.Enums; // Don't forget to import your Enum namespace
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.ToTable("Coupons");

            // 1. Identity
            builder.HasKey(x => x.CouponId); // Matches your entity property name

            // 2. Security (The Code)
            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(20); // "ABC-123-XYZ" is short, but 20 is safe

            // Ensure every coupon code is unique across the entire system
            builder.HasIndex(x => x.Code)
                .IsUnique();

            // 3. Status (The Enum)
            // Storing as String is better for readability in the database
            builder.Property(x => x.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            builder.HasQueryFilter(x => !EF.Property<bool>(x.Offer, "IsDeleted"));

            // 4. Relationships (Safety First!)
            // Restrict Delete: If a customer bought a coupon, you CANNOT delete the Offer or Customer.
            // This prevents data corruption.
            builder.HasOne(x => x.Offer)
                .WithMany() // Assuming Offer does not have a List<Coupon> Coupons property yet
                .HasForeignKey(x => x.OfferId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.CustomerId, x.Status, x.PurchasedAt });
        }
    }
}