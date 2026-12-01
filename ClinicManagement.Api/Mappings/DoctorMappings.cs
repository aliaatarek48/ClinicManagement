using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Mappings;

public static class DoctorMappings
{
    // The repository includes Clinic, so ClinicName is always available.
    public static DoctorDto ToDto(this Doctor doctor) => new(
        doctor.Id,
        doctor.FullName,
        doctor.Email,
        doctor.Phone,
        doctor.Title.ToString(),
        doctor.YearsOfExperience,
        doctor.ClinicId,
        doctor.Clinic.Name);

    public static DoctorV2Dto ToV2Dto(this Doctor doctor) => new(
        doctor.Id,
        doctor.FullName,
        doctor.Email,
        doctor.Phone,
        doctor.Title.ToString(),
        doctor.YearsOfExperience,
        new ClinicSummaryDto(doctor.Clinic.Id, doctor.Clinic.Name, doctor.Clinic.Location));

    public static Doctor ToEntity(this CreateDoctorDto dto) => new()
    {
        FullName = dto.FullName,
        Email = dto.Email,
        Phone = dto.Phone,
        Title = dto.Title,
        YearsOfExperience = dto.YearsOfExperience,
        ClinicId = dto.ClinicId
    };

    public static void UpdateFrom(this Doctor doctor, UpdateDoctorDto dto)
    {
        doctor.FullName = dto.FullName;
        doctor.Email = dto.Email;
        doctor.Phone = dto.Phone;
        doctor.Title = dto.Title;
        doctor.YearsOfExperience = dto.YearsOfExperience;
        doctor.ClinicId = dto.ClinicId;
    }
}
