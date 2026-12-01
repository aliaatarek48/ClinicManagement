using System.Security.Claims;
using ClinicManagement.Api.DTOs.Auth;

namespace ClinicManagement.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    // Everything comes from the token's claims — no database call (FR-U6).
    public static CurrentUserDto ToCurrentUser(this ClaimsPrincipal user) => new(
        user.FindFirstValue(ClaimTypes.NameIdentifier)!,
        user.FindFirstValue(ClaimTypes.Email)!,
        user.FindFirstValue(ClaimTypes.Name)!,
        user.FindAll(ClaimTypes.Role).Select(c => c.Value));
}
