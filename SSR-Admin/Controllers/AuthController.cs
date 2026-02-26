using Microsoft.AspNetCore.Mvc;
using SSR_Admin.Contracts;

namespace SSR_Admin.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Username and password are required.");
        }

        return Ok(new
        {
            message = $"Login request received for user '{request.Username}'"
        });
    }

    
}
