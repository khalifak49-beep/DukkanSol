using Dukkan.Application.Common;
using Dukkan.Application.Dtos;

namespace Dukkan.Application.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
        Task<Result> UpdateAsync(int id, UpdateCategoryDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
