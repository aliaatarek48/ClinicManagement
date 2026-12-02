namespace ClinicManagement.Api.DTOs.Patients;

public record PatientDto(
    int Id,
    string FullName,
    string Phone,
    string? Email,
    DateOnly DateOfBirth,
    string Gender,
    string PreferredLanguage);
