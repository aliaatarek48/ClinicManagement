namespace ClinicManagement.Api.Services.Interfaces;

public interface IHolidayService
{
    // false when it isn't a holiday, and also when the holidays service can't answer (BR-14: fail open).
    Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default);
}
