namespace ClinicManagement.Api.DTOs.Clinics;

public class UpdateClinicDto
{
    public string Name { get; set; } = null!;
    public string NameAr { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public string SpecialtyAr { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string Phone { get; set; } = null!;
}
