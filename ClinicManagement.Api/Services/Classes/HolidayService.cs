using ClinicManagement.Api.DTOs.External;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace ClinicManagement.Api.Services.Classes;

// A typed client: IHttpClientFactory creates the HttpClient with the base address and timeout from Program.cs.
public class HolidayService(
    HttpClient httpClient,
    IOptions<HolidayApiSettings> settings,
    IMemoryCache cache,
    ILogger<HolidayService> logger) : IHolidayService
{
    private readonly HolidayApiSettings _settings = settings.Value;

    public async Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default)
    {
        var holidays = await GetHolidaysAsync(date.Year, ct);
        if (holidays is null) return false;   // the API failed: fail open (BR-14)

        return holidays.Any(h => h.Date == date && (h.HolidayTypes?.Contains("Public") ?? true));
    }

    public async Task<bool> IsReachableAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await httpClient.GetAsync($"api/v4/Holidays/{_settings.CountryCode}/{DateTime.Now.Year}", ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    // One call per year — and never cache a failure.
    private async Task<List<PublicHolidayDto>?> GetHolidaysAsync(int year, CancellationToken ct)
    {
        var key = $"holidays:{year}";
        if (cache.TryGetValue(key, out List<PublicHolidayDto>? cached))
        {
            logger.LogDebug("Holiday cache hit for {Year}", year);
            return cached;
        }

        logger.LogDebug("Holiday cache miss for {Year}", year);
        var holidays = await FetchHolidaysAsync(year, ct);   // null when the API failed
        if (holidays is not null)
            cache.Set(key, holidays, TimeSpan.FromHours(24));

        return holidays;
    }

    private async Task<List<PublicHolidayDto>?> FetchHolidaysAsync(int year, CancellationToken ct)
    {
        try
        {
            logger.LogInformation("Calling the holiday API for {Year}", year);
            var response = await httpClient.GetAsync($"api/v4/Holidays/{_settings.CountryCode}/{year}", ct);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Holiday API returned {StatusCode} — booking allowed", (int)response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<List<PublicHolidayDto>>(ct) ?? [];
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(ex, "Holiday API unavailable — booking allowed");
            return null;
        }
        catch (System.Text.Json.JsonException ex)
        {
            // 200 OK, but the body isn't the list we expect: fail open too.
            logger.LogWarning(ex, "Holiday API response could not be read — booking allowed");
            return null;
        }
    }
}
