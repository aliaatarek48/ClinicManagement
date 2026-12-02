using ClinicManagement.Api.Entities.Enums;

namespace ClinicManagement.Api.DTOs.Doctors;

public class UpdateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string FullNameAr { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DoctorTitle Title { get; set; }
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}
