using ClinicManagement.Api.DTOs.Auth;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Extensions;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthService authService,
    IValidator<LoginDto> loginValidator,
    IValidator<RegisterDto> registerValidator) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var result = await loginValidator.ValidateAsync(dto);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        return Ok(await authService.LoginAsync(dto));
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
