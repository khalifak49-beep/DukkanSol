using Dukkan.Application.Dtos;
using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Application.Mappings
{
    public static class CategoryMapping
    {
        public static CategoryDto ToDto(this Category c)
        {
            return new CategoryDto(
                c.Id,
                c.Name,
                c.Description,
                c.Products.Count);
        }
    }
}
