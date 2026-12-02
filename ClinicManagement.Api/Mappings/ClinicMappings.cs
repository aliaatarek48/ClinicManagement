using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Localization;

namespace ClinicManagement.Api.Mappings;

public static class ClinicMappings
{
    // Name and specialty come back in the request's language (English by default).
    public static ClinicDto ToDto(this Clinic clinic) => new(
        clinic.Id,
        SupportedCultures.Pick(clinic.Name, clinic.NameAr),
        SupportedCultures.Pick(clinic.Specialty, clinic.SpecialtyAr),
        clinic.Location,
        clinic.Phone,
        clinic.IsActive);

    public static Clinic ToEntity(this CreateClinicDto dto) => new()
    {
        Name = dto.Name,
        NameAr = dto.NameAr,
        Specialty = dto.Specialty,
        SpecialtyAr = dto.SpecialtyAr,
        Location = dto.Location,
        Phone = dto.Phone
    };

    public static void UpdateFrom(this Clinic clinic, UpdateClinicDto dto)
    {
        clinic.Name = dto.Name;
        clinic.NameAr = dto.NameAr;
        clinic.Specialty = dto.Specialty;
        clinic.SpecialtyAr = dto.SpecialtyAr;
        clinic.Location = dto.Location;
        clinic.Phone = dto.Phone;
    }
}
