namespace ClinicManagement.Api.DTOs.Doctors;

// v2: the clinic is a nested object instead of a flat ClinicName.
public record DoctorV2Dto(
    int Id,
    string FullName,
    string Email,
    string Phone,
    string Title,
    int YearsOfExperience,
    ClinicSummaryDto Clinic);

public record ClinicSummaryDto(int Id, string Name, string Location);
