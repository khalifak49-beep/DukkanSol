using Dukkan.Application.Common;
using Dukkan.Application.Dtos;

namespace Dukkan.Application.Services
{
    public interface ICustomerService
    {
        Task<IReadOnlyList<CustomerDto>> GetAllAsync();
        Task<CustomerDto?> GetByIdAsync(int id);
        Task<Result<CustomerDto>> CreateAsync(CreateCustomerDto dto);
        Task<Result> UpdateAsync(int id, UpdateCustomerDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
