using Dukkan.Application.Interfaces;
using Dukkan.Domain.Models.ProductModule;
using Dukkan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dukkan.Infrastructure.Repositories
{
    // Only what the generic repository can't do: load Products (for ProductsCount) and check rule 6
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<IReadOnlyList<Category>> GetAllAsync()
            => await _set.Include(c => c.Products).ToListAsync();

        public override async Task<Category?> GetByIdAsync(int id)
            => await _set.Include(c => c.Products)
                         .FirstOrDefaultAsync(c => c.Id == id);

        public Task<bool> HasProductsAsync(int id)
            => _context.Products.AnyAsync(p => p.CategoryId == id);
    }
}
