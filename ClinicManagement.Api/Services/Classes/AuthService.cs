using ClinicManagement.Api.DTOs.Auth;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ClinicManagement.Api.Services.Classes;

public class AuthService(
    UserManager<ApplicationUser> users,
    ITokenService tokens,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);

        // BR-20: the same message for a wrong email and a wrong password.
        if (user is null || !await users.CheckPasswordAsync(user, dto.Password))
        {
            logger.LogWarning("Failed login for {Email}", dto.Email);
            throw new AppException("Invalid email or password.", StatusCodes.Status401Unauthorized);
        }

        var roles = await users.GetRolesAsync(user);
        return new AuthResponseDto(tokens.CreateAccessToken(user, roles), user.Email!, user.FullName, roles);
    }

    // BR-19: staff emails are unique; only an Admin calls this (see AuthController).
    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        if (await users.FindByEmailAsync(dto.Email) is not null)
            throw new ConflictException($"A staff account with the email '{dto.Email}' already exists.");

        var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, FullName = dto.FullName };

        var result = await users.CreateAsync(user, dto.Password);
        if (!result.Succeeded)   // e.g. the password doesn't meet Identity's rules
            throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, dto.Role);
        logger.LogInformation("Staff account {Email} created with role {Role}", dto.Email, dto.Role);

        return new UserDto(user.Id, user.FullName, user.Email, dto.Role);
    }
}
