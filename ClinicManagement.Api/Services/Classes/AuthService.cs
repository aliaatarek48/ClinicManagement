using ClinicManagement.Api.DTOs.Auth;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Resources;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace ClinicManagement.Api.Services.Classes;

public class AuthService(
    UserManager<ApplicationUser> users,
    ITokenService tokens,
    IRefreshTokenRepository refreshTokens,
    IOptions<JwtSettings> jwtOptions,
    IStringLocalizer<SharedResource> localizer,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);

        // BR-20: the same message for a wrong email and a wrong password.
        if (user is null || !await users.CheckPasswordAsync(user, dto.Password))
        {
            logger.LogWarning("Failed login for {Email}", dto.Email);
            throw new AppException(localizer["InvalidCredentials"], StatusCodes.Status401Unauthorized);
        }

        return await IssueTokensAsync(user);
    }

    // Rotation: every refresh revokes the token it used and issues a new pair.
    public async Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto dto)
    {
        var stored = await refreshTokens.FirstOrDefaultAsync(t => t.Token == dto.RefreshToken);

        if (stored is null || !stored.IsActive)   // unknown, expired or revoked: the same answer
            throw new AppException(localizer["InvalidRefreshToken"], StatusCodes.Status401Unauthorized);

        stored.RevokedAt = DateTime.UtcNow;
        await refreshTokens.UpdateAsync(stored);

        var user = await users.FindByIdAsync(stored.UserId);
        return await IssueTokensAsync(user!);
    }

    // BR-22: logout ends the sign-in on this device. Only the owner can revoke it.
    public async Task LogoutAsync(string userId, RefreshTokenRequestDto dto)
    {
        var stored = await refreshTokens.FirstOrDefaultAsync(t => t.Token == dto.RefreshToken);
        if (stored is null || !stored.IsActive || stored.UserId != userId) return;

        stored.RevokedAt = DateTime.UtcNow;
        await refreshTokens.UpdateAsync(stored);
    }

    // FR-U5: sign out from all devices.
    public async Task LogoutAllAsync(string userId)
    {
        var count = await refreshTokens.RevokeAllForUserAsync(userId, DateTime.UtcNow);
        logger.LogInformation("{Count} sessions revoked for user {UserId}", count, userId);
    }

    private async Task<AuthResponseDto> IssueTokensAsync(ApplicationUser user)
    {
        var roles = await users.GetRolesAsync(user);

        var refresh = new RefreshToken
        {
            Token = tokens.CreateRefreshToken(),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays)
        };
        await refreshTokens.AddAsync(refresh);

        return new AuthResponseDto(
            tokens.CreateAccessToken(user, roles),
            DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes),
            refresh.Token,
            refresh.ExpiresAt,
            user.Email!,
            user.FullName,
            roles);
    }

    // BR-19: staff emails are unique; only an Admin calls this (see AuthController).
    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        if (await users.FindByEmailAsync(dto.Email) is not null)
            throw new ConflictException(localizer["StaffEmailExists", dto.Email]);

        var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, FullName = dto.FullName };

        var result = await users.CreateAsync(user, dto.Password);
        if (!result.Succeeded)   // e.g. the password doesn't meet Identity's rules
            throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, dto.Role);
        logger.LogInformation("Staff account {Email} created with role {Role}", dto.Email, dto.Role);

        return new UserDto(user.Id, user.FullName, user.Email, dto.Role);
    }
}
