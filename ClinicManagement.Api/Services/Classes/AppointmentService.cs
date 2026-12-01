using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Entities.Enums;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;

namespace ClinicManagement.Api.Services.Classes;

public class AppointmentService(
    IAppointmentRepository appointments,
    IDoctorRepository doctors,
    IGenericRepository<Patient> patients) : IAppointmentService
{
    public async Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default)
        => (await appointments.SearchAsync(query.DoctorId, query.Date, ct)).Select(a => a.ToDto());

    public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => (await appointments.GetByIdWithDetailsAsync(id, ct))?.ToDto();

    // The validator already checked the input. Each business rule is one check, in order.
    public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
    {
        var doctor = await doctors.GetByIdWithClinicAsync(dto.DoctorId, ct)
            ?? throw new BadRequestException($"Doctor {dto.DoctorId} does not exist.");

        if (!await patients.AnyAsync(p => p.Id == dto.PatientId, ct))
            throw new BadRequestException($"Patient {dto.PatientId} does not exist.");

        if (!doctor.Clinic.IsActive)                                                          // BR-3
            throw new ConflictException($"Clinic '{doctor.Clinic.Name}' is inactive and can't take new bookings.");

        var end = dto.StartTime.AddMinutes(dto.DurationMinutes);
        if (await appointments.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))   // BR-12
            throw new ConflictException("The doctor already has an appointment at this time.");

        if (await appointments.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct)) // BR-13
            throw new ConflictException("The patient already has an appointment at this time.");

        var appointment = dto.ToEntity();
        await appointments.AddAsync(appointment, ct);

        return (await appointments.GetByIdWithDetailsAsync(appointment.Id, ct))!.ToDto();
    }

    // BR-15: only a Scheduled appointment, and only before it starts.
    public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointments.GetByIdAsync(id, ct);
        if (appointment is null) return false;

        if (appointment.Status != AppointmentStatus.Scheduled)
            throw new ConflictException($"The appointment is already {appointment.Status} and can't be cancelled.");

        if (appointment.StartTime <= DateTime.Now)
            throw new ConflictException("The appointment has already started and can't be cancelled.");

        appointment.Status = AppointmentStatus.Cancelled;
        await appointments.UpdateAsync(appointment, ct);
        return true;
    }
}
