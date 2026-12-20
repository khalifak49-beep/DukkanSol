using Dukkan.Application.Interfaces;
using Dukkan.Infrastructure.Data;
using Dukkan.Infrastructure.Identity;
using Dukkan.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Dukkan.Infrastructure
{
    // Infrastructure registers its own services. Program.cs calls AddInfrastructure(...).
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // One line for every table: ask for IGenericRepository<X>, get GenericRepository<X>
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Tables that need more than the generic repository
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();

            // Users and roles, without cookies (a JWT API does not want cookie login)
            services.AddIdentityCore<AppUser>(options =>
                {
                    options.Password.RequiredLength = 8;
                    options.User.RequireUniqueEmail = true;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
