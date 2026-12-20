using Dukkan.Application.Interfaces;
using Dukkan.Domain.Models.OrderModule;
using Dukkan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dukkan.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Everything OrderDto needs: customer, items + product, payment
        private IQueryable<Order> WithDetails()
            => _set.Include(o => o.Customer)
                   .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                   .Include(o => o.Payment);

        public override async Task<IReadOnlyList<Order>> GetAllAsync()
            => await WithDetails()
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

        public override async Task<Order?> GetByIdAsync(int id)
            => await WithDetails().FirstOrDefaultAsync(o => o.Id == id);

        public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(int customerId)
            => await WithDetails()
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
    }
}
