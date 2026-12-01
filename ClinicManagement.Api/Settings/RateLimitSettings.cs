namespace ClinicManagement.Api.Settings;

// Bound from the "RateLimiting" section. Lower the numbers in Development to demo 429 quickly.
public class RateLimitSettings
{
    public int GlobalPermitLimit { get; set; } = 100;   // per IP, per minute (NFR-4)
    public int AuthPermitLimit { get; set; } = 5;       // login / refresh per IP, per minute (NFR-3)
}
