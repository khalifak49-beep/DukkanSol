using System.ComponentModel.DataAnnotations;

namespace Dukkan.Application.Dtos
{
    public record RegisterDto(
        [Required, MaxLength(150)] string FullName,
        [Required, EmailAddress, MaxLength(256)] string Email,
        [Required, MinLength(8)] string Password
    );

    public record LoginDto(
        [Required, EmailAddress] string Email,
        [Required] string Password
    );

    public record AuthResultDto(
        bool Succeeded,
        string? Token,
        IEnumerable<string> Errors
    );
}
