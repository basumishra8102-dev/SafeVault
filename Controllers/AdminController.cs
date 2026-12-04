
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SafeVault.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    // GET: api/admin/dashboard
    [HttpGet("dashboard")]
    public IActionResult GetDashboard()
    {
        return Ok(new
        {
            message = "Welcome to the Admin Dashboard.",
            username = User.Identity?.Name,
            access = "Admin"
        });
    }

    // GET: api/admin/secure-data
    [HttpGet("secure-data")]
    public IActionResult GetSecureData()
    {
        return Ok(new
        {
            message = "This information is only available to administrators."
        });
    }
}
