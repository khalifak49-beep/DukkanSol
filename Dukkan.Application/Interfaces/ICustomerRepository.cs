using Dukkan.Domain.Models.Users;

namespace Dukkan.Application.Interfaces
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<Customer?> GetByUserIdAsync(string userId);
        Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null);
        Task<bool> HasOrdersAsync(int id);
    }
}
