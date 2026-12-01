namespace ClinicManagement.Api.DTOs.Appointments;

// Optional filters: they come from the query string, e.g. ?doctorId=3&date=2026-12-07
public class AppointmentQueryParameters
{
    public int? DoctorId { get; set; }
    public DateOnly? Date { get; set; }
}
