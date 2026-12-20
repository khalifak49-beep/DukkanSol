using Dukkan.Application.Common;
using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Application.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<PagedResult<Product>> GetPagedAsync(ProductQueryParams query);
        Task<bool> IsInAnyOrderAsync(int productId);
    }
}
