namespace ClinicManagement.Api.DTOs.Auth;

public record CurrentUserDto(string Id, string Email, string FullName, IEnumerable<string> Roles);
