using Dukkan.Application.Common;
using Dukkan.Application.Dtos;

namespace Dukkan.Application.Services
{
    public interface IOrderService
    {
        // Admin
        Task<IReadOnlyList<OrderDto>> GetAllAsync();
        Task<Result<IReadOnlyList<OrderDto>>> GetByCustomerIdAsync(int customerId);
        Task<Result> UpdateStatusAsync(int id, UpdateOrderStatusDto dto);

        // The logged-in user (userId comes from the token)
        Task<Result<IReadOnlyList<OrderDto>>> GetMineAsync(string userId);
        Task<Result<OrderDto>> GetByIdAsync(int id, string userId, bool isAdmin);
        Task<Result<OrderDto>> CreateAsync(string userId, CreateOrderDto dto);
    }
}
