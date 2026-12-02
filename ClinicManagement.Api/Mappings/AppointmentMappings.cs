using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Localization;

namespace ClinicManagement.Api.Mappings;

public static class AppointmentMappings
{
    // The repository includes Patient and Doctor.Clinic.
    public static AppointmentDto ToDto(this Appointment a) => new(
        a.Id,
        a.PatientId,
        a.Patient.FullName,
        a.DoctorId,
        SupportedCultures.Pick(a.Doctor.FullName, a.Doctor.FullNameAr),
        SupportedCultures.Pick(a.Doctor.Clinic.Name, a.Doctor.Clinic.NameAr),
        a.StartTime,
        a.EndTime,
        a.Reason,
        a.Status.ToString());

    public static Appointment ToEntity(this CreateAppointmentDto dto) => new()
    {
        PatientId = dto.PatientId,
        DoctorId = dto.DoctorId,
        StartTime = dto.StartTime,
        EndTime = dto.StartTime.AddMinutes(dto.DurationMinutes),
        Reason = dto.Reason
    };
}
