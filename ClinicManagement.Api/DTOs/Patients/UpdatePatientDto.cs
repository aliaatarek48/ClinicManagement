using ClinicManagement.Api.Entities.Enums;

namespace ClinicManagement.Api.DTOs.Patients;

public class UpdatePatientDto
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string PreferredLanguage { get; set; } = "ar";
}
