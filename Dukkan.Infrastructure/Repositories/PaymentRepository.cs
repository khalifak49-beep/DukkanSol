using Dukkan.Application.Interfaces;
using Dukkan.Domain.Models.PaymentModule;
using Dukkan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dukkan.Infrastructure.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<IReadOnlyList<Payment>> GetAllAsync()
            => await _set.OrderByDescending(p => p.PaidAt).ToListAsync();

        public Task<Payment?> GetByOrderIdAsync(int orderId)
            => _set.FirstOrDefaultAsync(p => p.OrderId == orderId);
    }
}
