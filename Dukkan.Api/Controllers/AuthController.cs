using Dukkan.Application.Dtos;
using Dukkan.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dukkan.Api.Controllers
{
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        // POST api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _auth.RegisterAsync(dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _auth.LoginAsync(dto);
            return result.Succeeded ? Ok(result) : Unauthorized(result);
        }
    }
}
