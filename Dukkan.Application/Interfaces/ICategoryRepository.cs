using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Application.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        // Rule 6: a category that still has products cannot be deleted
        Task<bool> HasProductsAsync(int id);
    }
}
