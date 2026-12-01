using ClinicManagement.Api.Services.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ClinicManagement.Api.HealthChecks;

// Degraded, not Unhealthy: bookings still work when the holiday API is down (we fail open).
public class HolidayApiHealthCheck(IHolidayService holidays) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
        => await holidays.IsReachableAsync(ct)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Degraded("Holiday API unreachable");
}
