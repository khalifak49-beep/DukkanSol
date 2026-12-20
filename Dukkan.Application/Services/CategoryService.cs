using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Interfaces;
using Dukkan.Application.Mappings;
using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categories;

        public CategoryService(ICategoryRepository categories)
        {
            _categories = categories;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllAsync()
        {
            var list = await _categories.GetAllAsync();
            return list.Select(c => c.ToDto()).ToList();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categories.GetByIdAsync(id);
            return category?.ToDto();
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _categories.AddAsync(category);
            await _categories.SaveChangesAsync();
            return category.ToDto();
        }

        public async Task<Result> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _categories.GetByIdAsync(id);
            if (category is null) return Error.NotFound($"Category {id} was not found.");

            category.Name = dto.Name;
            category.Description = dto.Description;
            await _categories.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var category = await _categories.GetByIdAsync(id);
            if (category is null) return Error.NotFound($"Category {id} was not found.");

            if (await _categories.HasProductsAsync(id))
                return Error.Conflict("Cannot delete a category that still has products.");

            _categories.Delete(category);
            await _categories.SaveChangesAsync();
            return Result.Success();
        }
    }
}
