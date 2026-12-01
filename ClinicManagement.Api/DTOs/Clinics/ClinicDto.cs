namespace ClinicManagement.Api.DTOs.Clinics;

public record ClinicDto(int Id, string Name, string Specialty, string Location, string Phone, bool IsActive);
