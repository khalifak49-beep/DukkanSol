using Dukkan.Domain.Models.PaymentModule;

namespace Dukkan.Application.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<Payment?> GetByOrderIdAsync(int orderId);
    }
}
