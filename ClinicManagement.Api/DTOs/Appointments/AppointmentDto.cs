namespace ClinicManagement.Api.DTOs.Appointments;

public record AppointmentDto(
    int Id,
    int PatientId,
    string PatientName,
    int DoctorId,
    string DoctorName,
    string ClinicName,
    DateTime StartTime,
    DateTime EndTime,
    string? Reason,
    string Status);
