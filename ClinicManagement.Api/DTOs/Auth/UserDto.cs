namespace ClinicManagement.Api.DTOs.Auth;

// What register returns: the new staff account (never a token for it).
public record UserDto(string Id, string FullName, string Email, string Role);
