using System.ComponentModel.DataAnnotations;

namespace Dukkan.Application.Dtos
{
    public record CategoryDto(
        int Id,
        string Name,
        string? Description,
        int ProductsCount
    );

    public record CreateCategoryDto(
        [Required, MaxLength(100)] string Name,
        [MaxLength(500)] string? Description
    );

    public record UpdateCategoryDto(
        [Required, MaxLength(100)] string Name,
        [MaxLength(500)] string? Description
    );
}
