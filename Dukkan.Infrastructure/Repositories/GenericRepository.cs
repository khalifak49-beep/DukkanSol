using Dukkan.Application.Interfaces;
using Dukkan.Domain.Models;
using Dukkan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dukkan.Infrastructure.Repositories
{
    // Written once, used for every table
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseClass
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _set;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _set = context.Set<T>(); // the DbSet for whatever T is: Products, Categories...
        }

        public virtual async Task<IReadOnlyList<T>> GetAllAsync() => await _set.ToListAsync();

        public virtual async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

        public Task<bool> ExistsAsync(int id) => _set.AnyAsync(e => e.Id == id);

        public async Task AddAsync(T entity) => await _set.AddAsync(entity);

        public void Update(T entity) => _set.Update(entity);

        public void Delete(T entity) => _set.Remove(entity);

        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
