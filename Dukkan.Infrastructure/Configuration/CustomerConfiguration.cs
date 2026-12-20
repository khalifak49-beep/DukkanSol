using Dukkan.Domain.Models.Users;
using Dukkan.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dukkan.Infrastructure.Configuration
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(c => c.FullName).IsRequired().HasMaxLength(150);
            builder.Property(c => c.Email).IsRequired().HasMaxLength(256);
            builder.HasIndex(c => c.Email).IsUnique();
            builder.Property(c => c.PhoneNumber).HasMaxLength(20);
            builder.Property(c => c.Address).HasMaxLength(500);

            // Customer 1 --- N Order
            builder.HasMany(c => c.Orders)
                   .WithOne(o => o.Customer)
                   .HasForeignKey(o => o.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // One login, one Customer row.
            // HasOne<AppUser>() with no navigation: Customer has no AppUser property,
            // because Domain cannot see Infrastructure.
            builder.HasOne<AppUser>()
                   .WithOne()
                   .HasForeignKey<Customer>(c => c.UserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
