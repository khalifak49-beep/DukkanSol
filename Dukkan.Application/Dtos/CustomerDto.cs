using System.ComponentModel.DataAnnotations;

namespace Dukkan.Application.Dtos
{
    public record CustomerDto(
        int Id,
        string FullName,
        string Email,
        string? PhoneNumber,
        string? Address
    );

    public record CreateCustomerDto(
        [Required, MaxLength(150)] string FullName,
        [Required, EmailAddress, MaxLength(256)] string Email,
        [Phone, MaxLength(20)] string? PhoneNumber,
        [MaxLength(500)] string? Address
    );

    public record UpdateCustomerDto(
        [Required, MaxLength(150)] string FullName,
        [Required, EmailAddress, MaxLength(256)] string Email,
        [Phone, MaxLength(20)] string? PhoneNumber,
        [MaxLength(500)] string? Address
    );
}
