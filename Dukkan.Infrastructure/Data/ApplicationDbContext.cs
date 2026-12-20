using Dukkan.Domain.Models.OrderModule;
using Dukkan.Domain.Models.PaymentModule;
using Dukkan.Domain.Models.ProductModule;
using Dukkan.Domain.Models.Users;
using Dukkan.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dukkan.Infrastructure.Data
{
    // IdentityDbContext adds AspNetUsers, AspNetRoles, AspNetUserRoles ...
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Identity tables: without this the migration fails

            // Picks up every IEntityTypeConfiguration<T> in the Configuration folder
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
