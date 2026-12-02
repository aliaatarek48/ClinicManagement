using ClinicManagement.Api.Entities.Enums;

namespace ClinicManagement.Api.Entities;

public class Doctor : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string FullNameAr { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DoctorTitle Title { get; set; }
    public int YearsOfExperience { get; set; }

    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = [];
}
