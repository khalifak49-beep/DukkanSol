using Dukkan.Domain.Models.OrderModule;

namespace Dukkan.Application.Interfaces
{
    // GetAllAsync and GetByIdAsync are overridden to load the customer, items + products and payment
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<IReadOnlyList<Order>> GetByCustomerIdAsync(int customerId);
    }
}
