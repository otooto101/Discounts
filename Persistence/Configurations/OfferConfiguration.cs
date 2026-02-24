using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class OfferConfiguration : IEntityTypeConfiguration<Offer>
    {
        // i have many index because i think this application is more designed to be read only operations prioritized
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(x => x.ImageFile)
                .HasMaxLength(500);

            builder.Property(x => x.RejectionReason)
                .HasMaxLength(500);

            builder.Property(x => x.OriginalPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.DiscountedPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            // --- Concurrency ---
            builder.Property(x => x.RowVersion)
                .IsRowVersion();

            builder.HasOne(x => x.Merchant)
                .WithMany(m => m.Offers)
                .HasForeignKey(x => x.MerchantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Inventory)
                .WithOne(i => i.Offer)
                .HasForeignKey<OfferInventory>(i => i.OfferId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property<bool>("IsDeleted").HasDefaultValue(false);
            builder.HasQueryFilter(x => !EF.Property<bool>(x, "IsDeleted"));

            builder.HasIndex("IsDeleted", nameof(Offer.Status), nameof(Offer.CategoryId), nameof(Offer.CreatedAt))
                   .IsDescending(false, false, false, true);
            // Status + Expiry (For the background cleanup and public visibility)
            builder.HasIndex("IsDeleted", nameof(Offer.Status), nameof(Offer.EndDate));
            // Foreign Keys (Standard practice for JOIN performance)
            builder.HasIndex(x => x.CategoryId);
            builder.HasIndex(x => x.MerchantId);

            // Text Search (Your "FTS" simulation)
            builder.HasIndex(x => x.Title)
                .IsUnique(false);
            // Pricing Filter (Helps range searches)
            builder.HasIndex(x => x.DiscountedPrice)
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex("IsDeleted", nameof(Offer.Status), nameof(Offer.CreatedAt))
               .IsDescending(false, false, true);
        }
    }
}