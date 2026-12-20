using System.ComponentModel.DataAnnotations;

namespace Dukkan.Application.Dtos
{
    // Out: what the client sees
    public record ProductDto(
        int Id,
        string Name,
        string? Description,
        decimal Price,
        int StockQuantity,
        int CategoryId,
        string CategoryName
    );

    // In: what the client sends to create a product
    public record CreateProductDto(
        [Required, MaxLength(200)] string Name,
        [MaxLength(1000)] string? Description,
        [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be greater than 0.")] decimal Price,
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")] int StockQuantity,
        [Range(1, int.MaxValue, ErrorMessage = "CategoryId is required.")] int CategoryId
    );

    // In: what the client sends to update a product
    public record UpdateProductDto(
        [Required, MaxLength(200)] string Name,
        [MaxLength(1000)] string? Description,
        [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be greater than 0.")] decimal Price,
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")] int StockQuantity,
        [Range(1, int.MaxValue, ErrorMessage = "CategoryId is required.")] int CategoryId
    );
}
