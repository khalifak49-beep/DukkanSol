using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Interfaces;
using Dukkan.Domain.Models.Users;
using Dukkan.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Dukkan.Infrastructure.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _users;
        private readonly ApplicationDbContext _context;
        private readonly JwtSettings _jwt;

        public AuthService(UserManager<AppUser> users, ApplicationDbContext context, JwtSettings jwt)
        {
            _users = users;
            _context = context;
            _jwt = jwt;
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            // The user and the customer are saved together, or not at all
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var user = new AppUser { UserName = email, Email = email };
            var result = await _users.CreateAsync(user, dto.Password); // saves a hash, never the password
            if (!result.Succeeded)
                return new AuthResultDto(false, null, result.Errors.Select(e => e.Description));

            await _users.AddToRoleAsync(user, Roles.Customer);

            // If the admin already added this customer (e.g. a walk-in), link it instead of making a second one
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            if (customer is null)
            {
                _context.Customers.Add(new Customer { FullName = dto.FullName, Email = email, UserId = user.Id });
            }
            else if (customer.UserId is null)
            {
                customer.UserId = user.Id;
            }
            else
            {
                return new AuthResultDto(false, null, new[] { "This email is already registered." });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await LoginAsync(new LoginDto(email, dto.Password)); // give a token right away
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto)
        {
            var user = await _users.FindByEmailAsync(dto.Email.Trim());

            // One message for both cases: never tell an attacker which emails exist
            if (user is null || !await _users.CheckPasswordAsync(user, dto.Password))
                return new AuthResultDto(false, null, new[] { "Wrong email or password" });

            var roles = await _users.GetRolesAsync(user);
            var token = CreateToken(user, roles);
            return new AuthResultDto(true, token, Array.Empty<string>());
        }

        private string CreateToken(AppUser user, IList<string> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email!)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
