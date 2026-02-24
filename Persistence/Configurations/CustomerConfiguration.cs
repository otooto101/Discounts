using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(x => x.CustomerId);

            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IdentityId)
                .IsRequired()
                .HasMaxLength(450);

            // --- INDEXES ---
            builder.HasIndex(x => x.IdentityId)
                .IsUnique();

            builder.Property(c => c.FullName)
                .HasComputedColumnSql("[FirstName] + ' ' + [LastName]", stored: true);

            builder.HasIndex(c => c.FullName);
        }
    }
}
