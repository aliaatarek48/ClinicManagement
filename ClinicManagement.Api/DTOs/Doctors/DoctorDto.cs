namespace ClinicManagement.Api.DTOs.Doctors;

public record DoctorDto(
    int Id,
    string FullName,
    string Email,
    string Phone,
    string Title,
    int YearsOfExperience,
    int ClinicId,
    string ClinicName);
