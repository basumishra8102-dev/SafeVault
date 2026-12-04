
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SafeVault.Controllers;

[ApiController]
[Route("error")]
[AllowAnonymous]
public class ErrorController : ControllerBase
{
    [HttpGet]
    public IActionResult HandleError()
    {
        return StatusCode(500, new
        {
            status = 500,
            message = "An unexpected server error occurred. Please try again later."
        });
    }
}

