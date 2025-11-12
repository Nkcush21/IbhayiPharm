using Microsoft.AspNetCore.Mvc;
using IbhayiPharm.Business.Services;

namespace IbhayiPharm.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;

    public AuthController(IAuthenticationService authService)
    {
        _authService = authService;
    }

    [HttpPost("register-customer")]
    public async Task<IActionResult> RegisterCustomer(
        [FromBody] RegisterCustomerRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, message, user) = await _authService.RegisterCustomerAsync(
            request.FirstName,
            request.LastName,
            request.Email,
            request.IdNumber,
            request.Cellphone,
            request.Password,
            request.Allergies
        );

        if (!success)
            return BadRequest(new { message });

        return Ok(new { message, userId = user?.Id });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, message, token) = await _authService.LoginAsync(
            request.Email,
            request.Password
        );

        if (!success)
        {
            if (message == "FirstTimeLoginRequired")
                return StatusCode(403, new { message = "Please change your password on first login" });
            return Unauthorized(new { message });
        }

        return Ok(new { token, message });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var success = await _authService.ResetPasswordAsync(request.Email);

        if (!success)
            return NotFound(new { message = "User not found" });

        return Ok(new { message = "Password reset email sent" });
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userId, out var id))
            return Unauthorized();

        var success = await _authService.ChangePasswordAsync(
            id,
            request.CurrentPassword,
            request.NewPassword
        );

        if (!success)
            return BadRequest(new { message = "Failed to change password. Check your current password." });

        return Ok(new { message = "Password changed successfully" });
    }
}

public class RegisterCustomerRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Cellphone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Allergies { get; set; }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
