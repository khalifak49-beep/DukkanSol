using Dukkan.Domain.Models.OrderModule;
using Dukkan.Domain.Models.PaymentModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dukkan.Infrastructure.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.TotalAmount).HasPrecision(18, 2);

            // Store the enum as text ("Pending", "Paid", ...) instead of a number
            builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

            // Order 1 --- N OrderItem (deleting an order deletes its items)
            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Order 1 --- 1 Payment (FK lives on Payment)
            builder.HasOne(o => o.Payment)
                   .WithOne(p => p.Order)
                   .HasForeignKey<Payment>(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
