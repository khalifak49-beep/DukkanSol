using Dukkan.Application.Common;
using Dukkan.Application.Dtos;

namespace Dukkan.Application.Services
{
    public interface IPaymentService
    {
        // Admin
        Task<IReadOnlyList<PaymentDto>> GetAllAsync();
        Task<PaymentDto?> GetByIdAsync(int id);

        // The logged-in user (owner of the order) or an admin
        Task<Result<PaymentDto>> GetByOrderIdAsync(int orderId, string userId, bool isAdmin);
        Task<Result<PaymentDto>> CreateAsync(CreatePaymentDto dto, string userId, bool isAdmin);
    }
}
