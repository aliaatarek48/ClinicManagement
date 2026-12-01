namespace ClinicManagement.Api.DTOs.External;

// Only the fields we need from the public holidays API response.
public record PublicHolidayDto(DateOnly Date, string Name, string[]? HolidayTypes);
