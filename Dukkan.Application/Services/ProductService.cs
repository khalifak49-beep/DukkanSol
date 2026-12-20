using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Interfaces;
using Dukkan.Application.Mappings;
using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _products;
        private readonly ICategoryRepository _categories;

        public ProductService(IProductRepository products, ICategoryRepository categories)
        {
            _products = products;
            _categories = categories;
        }

        public async Task<PagedResult<ProductDto>> GetPagedAsync(ProductQueryParams query)
        {
            var page = await _products.GetPagedAsync(query);
            return new PagedResult<ProductDto>
            {
                Items = page.Items.Select(p => p.ToDto()).ToList(),
                TotalCount = page.TotalCount,
                PageNumber = page.PageNumber,
                PageSize = page.PageSize
            };
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _products.GetByIdAsync(id);
            return product?.ToDto();
        }

        public async Task<Result<ProductDto>> CreateAsync(CreateProductDto dto)
        {
            if (dto.Price <= 0)
                return Error.Validation("Price must be greater than 0.");

            // Rule 1: a product belongs to exactly one (existing) category
            if (!await _categories.ExistsAsync(dto.CategoryId))
                return Error.Validation($"Category {dto.CategoryId} does not exist.");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };

            await _products.AddAsync(product);
            await _products.SaveChangesAsync(); // now Id is set

            var saved = await _products.GetByIdAsync(product.Id); // reload with Category
            return saved!.ToDto();
        }

        public async Task<Result> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _products.GetByIdAsync(id);
            if (product is null) return Error.NotFound($"Product {id} was not found.");

            if (dto.Price <= 0)
                return Error.Validation("Price must be greater than 0.");

            if (product.CategoryId != dto.CategoryId && !await _categories.ExistsAsync(dto.CategoryId))
                return Error.Validation($"Category {dto.CategoryId} does not exist.");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price; // old orders keep their own UnitPrice (rule 3)
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;

            _products.Update(product);
            await _products.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var product = await _products.GetByIdAsync(id);
            if (product is null) return Error.NotFound($"Product {id} was not found.");

            if (await _products.IsInAnyOrderAsync(id))
                return Error.Conflict("Cannot delete a product that appears in orders.");

            _products.Delete(product);
            await _products.SaveChangesAsync();
            return Result.Success();
        }
    }
}
