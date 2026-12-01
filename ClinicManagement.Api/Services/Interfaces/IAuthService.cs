using ClinicManagement.Api.DTOs.Auth;

namespace ClinicManagement.Api.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<UserDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto dto);
    Task LogoutAsync(string userId, RefreshTokenRequestDto dto);
    Task LogoutAllAsync(string userId);
}
