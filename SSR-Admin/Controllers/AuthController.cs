using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SSR_Admin.Contracts;
using SSR_Admin.Data;

namespace SSR_Admin.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthController(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await SignInAsync(request);

        if (!result.Succeeded)
        {
            return Unauthorized("Invalid username or password.");
        }

        return Ok(new
        {
            message = "Login succeeded."
        });
    }

    [AllowAnonymous]
    [HttpPost("/auth/login")]
    public async Task<IActionResult> LoginForm([FromForm] LoginRequest request, [FromQuery] string? returnUrl = "/")
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return LocalRedirect("/login?error=Username%20and%20password%20are%20required.");
        }

        var result = await SignInAsync(request);

        if (!result.Succeeded)
        {
            return LocalRedirect("/login?error=Invalid%20username%20or%20password.");
        }

        if (!Url.IsLocalUrl(returnUrl))
        {
            returnUrl = "/";
        }

        return LocalRedirect(returnUrl!);
    }

    [Authorize]
    [HttpPost("/auth/logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return LocalRedirect("/login");
    }

    private async Task<Microsoft.AspNetCore.Identity.SignInResult> SignInAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Microsoft.AspNetCore.Identity.SignInResult.Failed;
        }

        await _signInManager.SignOutAsync();

        return await _signInManager.PasswordSignInAsync(
            request.Username,
            request.Password,
            isPersistent: true,
            lockoutOnFailure: false);
    }
}
