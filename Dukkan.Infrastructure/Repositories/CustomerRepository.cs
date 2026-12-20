using Dukkan.Application.Interfaces;
using Dukkan.Domain.Models.Users;
using Dukkan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dukkan.Infrastructure.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public Task<Customer?> GetByUserIdAsync(string userId)
            => _set.FirstOrDefaultAsync(c => c.UserId == userId);

        public Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null)
            => _set.AnyAsync(c => c.Email == email && c.Id != excludeCustomerId);

        public Task<bool> HasOrdersAsync(int id)
            => _context.Orders.AnyAsync(o => o.CustomerId == id);
    }
}
