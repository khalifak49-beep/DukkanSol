using Dukkan.Application.Dtos;
using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Application.Mappings
{
    public static class ProductMapping
    {
        // Category must be loaded (Include in the repository)
        public static ProductDto ToDto(this Product p)
        {
            return new ProductDto(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.StockQuantity,
                p.CategoryId,
                p.Category.Name);
        }
    }
}
