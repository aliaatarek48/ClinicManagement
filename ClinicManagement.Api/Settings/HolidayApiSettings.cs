namespace ClinicManagement.Api.Settings;

// Bound from the "HolidayApi" section of appsettings.json (Options pattern).
public class HolidayApiSettings
{
    public string BaseUrl { get; set; } = null!;
    public string CountryCode { get; set; } = "EG";
}
