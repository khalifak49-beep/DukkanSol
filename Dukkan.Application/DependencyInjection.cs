using Dukkan.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Dukkan.Application
{
    // The Application layer registers its own services. Program.cs calls AddApplication().
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IPaymentService, PaymentService>();
            return services;
        }
    }
}
