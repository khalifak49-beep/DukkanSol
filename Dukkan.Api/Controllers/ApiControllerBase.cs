using System.Security.Claims;
using Dukkan.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Dukkan.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class ApiControllerBase : ControllerBase
    {
        // Who is calling? Read from the JWT token
        protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        protected bool IsAdmin => User.IsInRole(Roles.Admin);

        // Turns a service error into the right HTTP status code
        protected IActionResult HandleError(Error error)
        {
            var body = new { error = error.Message };

            return error.Type switch
            {
                ErrorType.NotFound => NotFound(body),
                ErrorType.Conflict => Conflict(body),
                ErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, body),
                _ => BadRequest(body)
            };
        }
    }
}
