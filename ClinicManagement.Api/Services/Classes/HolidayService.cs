using ClinicManagement.Api.DTOs.External;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Settings;
using Microsoft.Extensions.Options;

namespace ClinicManagement.Api.Services.Classes;

// A typed client: IHttpClientFactory creates the HttpClient with the base address and timeout from Program.cs.
public class HolidayService(
    HttpClient httpClient,
    IOptions<HolidayApiSettings> settings,
    ILogger<HolidayService> logger) : IHolidayService
{
    private readonly HolidayApiSettings _settings = settings.Value;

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

    public async Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default)
    {
        try
        {
            var response = await httpClient.GetAsync($"api/v4/Holidays/{_settings.CountryCode}/{date.Year}", ct);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Holiday API returned {StatusCode} — booking allowed", (int)response.StatusCode);
                return false;
            }

            var holidays = await response.Content.ReadFromJsonAsync<List<PublicHolidayDto>>(ct) ?? [];
            return holidays.Any(h => h.Date == date && (h.HolidayTypes?.Contains("Public") ?? true));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(ex, "Holiday API unavailable — booking allowed");
            return false;
        }
        catch (System.Text.Json.JsonException ex)
        {
            // 200 OK, but the body isn't the list we expect: fail open too.
            logger.LogWarning(ex, "Holiday API response could not be read — booking allowed");
            return false;
        }
    }
}
