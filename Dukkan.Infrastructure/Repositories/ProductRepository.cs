using Dukkan.Application.Common;
using Dukkan.Application.Interfaces;
using Dukkan.Domain.Models.ProductModule;
using Dukkan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dukkan.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<IReadOnlyList<Product>> GetAllAsync()
            => await _set.Include(p => p.Category).ToListAsync();

        public override async Task<Product?> GetByIdAsync(int id)
            => await _set.Include(p => p.Category)
                         .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<PagedResult<Product>> GetPagedAsync(ProductQueryParams p)
        {
            IQueryable<Product> query = _set.AsNoTracking().Include(x => x.Category);

            // Filters go BEFORE CountAsync, so TotalCount counts only matching rows
            if (!string.IsNullOrWhiteSpace(p.Search))
                query = query.Where(x => x.Name.Contains(p.Search));

            if (p.CategoryId is not null)
                query = query.Where(x => x.CategoryId == p.CategoryId);

            var total = await query.CountAsync();             // trip 1: how many rows in all?

            var items = await query
                .OrderBy(x => x.Name).ThenBy(x => x.Id)        // a page needs a fixed order
                .Skip((p.PageNumber - 1) * p.PageSize)         // jump over the earlier pages
                .Take(p.PageSize)                              // keep one page
                .ToListAsync();                                // trip 2: only these rows

            return new PagedResult<Product>
            {
                Items = items,
                TotalCount = total,
                PageNumber = p.PageNumber,
                PageSize = p.PageSize
            };
        }

        public Task<bool> IsInAnyOrderAsync(int productId)
            => _context.OrderItems.AnyAsync(i => i.ProductId == productId);
    }
}
