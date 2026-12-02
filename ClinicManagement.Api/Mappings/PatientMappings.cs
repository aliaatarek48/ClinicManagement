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
        patient.Gender.ToString(),
        patient.PreferredLanguage);

    public static PatientV2Dto ToV2Dto(this Patient patient) => new(
        patient.Id,
        patient.FullName,
        patient.Phone,
        patient.Email,
        AgeOn(patient.DateOfBirth, DateOnly.FromDateTime(DateTime.Now)),
        patient.Gender.ToString());

    // Whole years: one less if this year's birthday hasn't come yet.
    private static int AgeOn(DateOnly birth, DateOnly today)
    {
        var age = today.Year - birth.Year;
        if (birth > today.AddYears(-age)) age--;
        return age;
    }

    public static Patient ToEntity(this CreatePatientDto dto) => new()
    {
        FullName = dto.FullName,
        Phone = dto.Phone,
        Email = dto.Email,
        DateOfBirth = dto.DateOfBirth,
        Gender = dto.Gender,
        PreferredLanguage = dto.PreferredLanguage
    };

    public static void UpdateFrom(this Patient patient, UpdatePatientDto dto)
    {
        patient.FullName = dto.FullName;
        patient.Phone = dto.Phone;
        patient.Email = dto.Email;
        patient.DateOfBirth = dto.DateOfBirth;
        patient.Gender = dto.Gender;
        patient.PreferredLanguage = dto.PreferredLanguage;
    }
}
