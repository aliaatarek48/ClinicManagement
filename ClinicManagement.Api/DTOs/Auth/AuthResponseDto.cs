namespace ClinicManagement.Api.DTOs.Auth;

public record AuthResponseDto(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    string Email,
    string FullName,
    IEnumerable<string> Roles);
