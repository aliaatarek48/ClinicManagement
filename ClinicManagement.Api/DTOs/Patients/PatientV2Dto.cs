namespace ClinicManagement.Api.DTOs.Patients;

// v2: the age instead of the date of birth.
public record PatientV2Dto(int Id, string FullName, string Phone, string? Email, int Age, string Gender);
