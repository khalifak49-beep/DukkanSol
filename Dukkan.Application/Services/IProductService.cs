using Dukkan.Application.Common;
using Dukkan.Application.Dtos;

namespace Dukkan.Application.Services
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> GetPagedAsync(ProductQueryParams query);
        Task<ProductDto?> GetByIdAsync(int id);
        Task<Result<ProductDto>> CreateAsync(CreateProductDto dto);
        Task<Result> UpdateAsync(int id, UpdateProductDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
