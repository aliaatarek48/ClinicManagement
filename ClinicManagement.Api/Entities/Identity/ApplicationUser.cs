using Microsoft.AspNetCore.Identity;

namespace ClinicManagement.Api.Entities.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = null!;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
