using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
    {
        public void Configure(EntityTypeBuilder<Merchant> builder)
        {
            builder.HasKey(x => x.MerchantId);

            builder.Property(x => x.CompanyName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.ContactEmail)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.IdentityId)
                .IsRequired()
                .HasMaxLength(450); // Standard length for Identity GUIDs

            // Create a UNIQUE INDEX on IdentityId.
            // This makes lookups like "FindMerchantByAuthId" instant.
            builder.HasIndex(x => x.IdentityId)
                .IsUnique();

            builder.HasIndex(x => x.CompanyName);

            builder.HasIndex(x => x.ContactEmail);
        }
    }
}
