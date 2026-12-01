using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Mappings;

public static class ClinicMappings
{
    public static ClinicDto ToDto(this Clinic clinic)
        => new(clinic.Id, clinic.Name, clinic.Specialty, clinic.Location, clinic.Phone, clinic.IsActive);

    public static Clinic ToEntity(this CreateClinicDto dto) => new()
    {
        Name = dto.Name,
        Specialty = dto.Specialty,
        Location = dto.Location,
        Phone = dto.Phone
    };

    public static void UpdateFrom(this Clinic clinic, UpdateClinicDto dto)
    {
        clinic.Name = dto.Name;
        clinic.Specialty = dto.Specialty;
        clinic.Location = dto.Location;
        clinic.Phone = dto.Phone;
    }
}
