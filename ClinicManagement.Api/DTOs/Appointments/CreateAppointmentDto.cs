namespace ClinicManagement.Api.DTOs.Appointments;

public class CreateAppointmentDto
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }   // the service computes EndTime
    public string? Reason { get; set; }
}
