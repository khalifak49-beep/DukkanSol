using Dukkan.Domain.Models.PaymentModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dukkan.Infrastructure.Configuration
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.Property(p => p.Amount).HasPrecision(18, 2);

            // Store the enum as text ("Card") instead of a number
            builder.Property(p => p.Method).HasConversion<string>().HasMaxLength(20);

            // One payment per order
            builder.HasIndex(p => p.OrderId).IsUnique();
        }
    }
}
