using CrimeManagement.Application.DTOs.Auth;
using CrimeManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CrimeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserDto dto)
    {
        var result =
            await _authService.RegisterAsync(dto);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(
    [FromBody] LoginDto dto)
    {
        var result =
            await _authService.LoginAsync(dto);

        if (!result.IsSuccess)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }
    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var email =
            User.FindFirst(ClaimTypes.Email)?.Value;

        var role =
            User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new
        {
            UserId = userId,
            Email = email,
            Role = role
        });
    }
}
