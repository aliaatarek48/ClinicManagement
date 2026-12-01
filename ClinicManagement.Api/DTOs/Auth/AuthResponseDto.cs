namespace ClinicManagement.Api.DTOs.Auth;

public record AuthResponseDto(
    string AccessToken,
    string Email,
    string FullName,
    IEnumerable<string> Roles);
