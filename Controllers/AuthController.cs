using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;

    public AuthController(UserService userService)
    {
        _userService = userService;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        // Normalize user input before checking duplicates
        request.Username = request.Username.Trim().ToLowerInvariant();
        request.Email = request.Email.Trim().ToLowerInvariant();

        if (await _userService.UsernameExistsAsync(request.Username))
        {
            return Conflict(new { message = "Username already exists." });
        }

        if (await _userService.EmailExistsAsync(request.Email))
        {
            return Conflict(new { message = "Email already exists." });
        }

        await _userService.RegisterAsync(request);

        return Ok(new { message = "Registration successful." });
    }

    // POST: api/auth/login
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        // Normalize username before database lookup
        var username = request.Username.Trim().ToLowerInvariant();

        var user = await _userService.GetByUsernameAsync(username);

        if (user == null ||
            !_userService.VerifyPassword(user, request.Password))
        {
            return Unauthorized(new
            {
                message = "Invalid username or password."
            });
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return Ok(new
        {
            message = "Login successful.",
            username = user.Username,
            role = user.Role
        });
    }

    // POST: api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Ok(new { message = "Logout successful." });
    }
}
