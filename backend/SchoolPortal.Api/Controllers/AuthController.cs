using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AuthService auth, ILogger<AuthController> log) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        try
        {
            var result = await auth.Register(request);

            if (result == null)
            {
                return Conflict(new { message = "Email is already registered." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Registration failed");
            return StatusCode(500, new { message = "Registration failed. Please try again." });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        try
        {
            var result = await auth.Login(request);

            if (result == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Login failed");
            return StatusCode(500, new { message = "Login failed. Please try again." });
        }
    }
}
