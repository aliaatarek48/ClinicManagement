namespace ClinicManagement.Api.Settings;

// Bound from the "Jwt" section. The Key is NOT in appsettings: it comes from User Secrets.
public class JwtSettings
{
    public string Key { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public int AccessTokenMinutes { get; set; }
    public int RefreshTokenDays { get; set; }
}
