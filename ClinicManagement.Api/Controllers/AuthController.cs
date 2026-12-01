using System.Security.Claims;
using ClinicManagement.Api.DTOs.Auth;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Extensions;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ClinicManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthService authService,
    IValidator<LoginDto> loginValidator,
    IValidator<RegisterDto> registerValidator) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var result = await loginValidator.ValidateAsync(dto);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        return Ok(await authService.LoginAsync(dto));
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshTokenRequestDto dto)
        => Ok(await authService.RefreshAsync(dto));

    // [Authorize]: the user id comes from the token, so nobody can revoke someone else's session.
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenRequestDto dto)
    {
        await authService.LogoutAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto);
        return NoContent();
    }

    [Authorize]
    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll()
    {
        await authService.LogoutAllAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return NoContent();
    }

    // Any signed-in user: who does this token belong to?
    [Authorize]
    [HttpGet("me")]
    public ActionResult<CurrentUserDto> Me() => Ok(User.ToCurrentUser());

    // No public sign-up: only an Admin creates staff accounts.
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
    {
        var result = await registerValidator.ValidateAsync(dto);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        var user = await authService.RegisterAsync(dto);
        return StatusCode(StatusCodes.Status201Created, user);
    }
}
