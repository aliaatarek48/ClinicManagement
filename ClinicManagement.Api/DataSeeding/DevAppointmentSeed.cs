using ClinicManagement.Api.Entities.Enums;

namespace ClinicManagement.Api.DataSeeding;

// appointments.dev.json stores days relative to today, so the No-Show job always has data to work on.
public class DevAppointmentSeed
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int DayOffset { get; set; }          // -1 = yesterday, 1 = tomorrow
    public TimeOnly Time { get; set; }
    public int DurationMinutes { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Reason { get; set; }
}
