using Dukkan.Domain.Models;

namespace Dukkan.Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseClass
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<int> SaveChangesAsync();
    }
}
