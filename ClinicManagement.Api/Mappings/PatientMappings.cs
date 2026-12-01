using ClinicManagement.Api.DTOs.Patients;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Mappings;

public static class PatientMappings
{
    public static PatientDto ToDto(this Patient patient) => new(
        patient.Id,
        patient.FullName,
        patient.Phone,
        patient.Email,
        patient.DateOfBirth,
        patient.Gender.ToString());

    public static Patient ToEntity(this CreatePatientDto dto) => new()
    {
        FullName = dto.FullName,
        Phone = dto.Phone,
        Email = dto.Email,
        DateOfBirth = dto.DateOfBirth,
        Gender = dto.Gender
    };

    public static void UpdateFrom(this Patient patient, UpdatePatientDto dto)
    {
        patient.FullName = dto.FullName;
        patient.Phone = dto.Phone;
        patient.Email = dto.Email;
        patient.DateOfBirth = dto.DateOfBirth;
        patient.Gender = dto.Gender;
    }
}
