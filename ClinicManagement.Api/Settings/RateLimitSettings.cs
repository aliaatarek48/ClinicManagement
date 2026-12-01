namespace ClinicManagement.Api.Settings;

// Bound from the "RateLimiting" section. Lower the numbers in Development to demo 429 quickly.
public class RateLimitSettings
{
    public int GlobalPermitLimit { get; set; } = 100;   // per IP, per minute (NFR-4)
    public int AuthPermitLimit { get; set; } = 5;       // login / refresh per IP, per minute (NFR-3)

    // Booking: a token bucket per signed-in user (NFR-4)
    public int BookingTokenLimit { get; set; } = 10;
    public int BookingTokensPerPeriod { get; set; } = 2;
    public int BookingReplenishSeconds { get; set; } = 60;
}
