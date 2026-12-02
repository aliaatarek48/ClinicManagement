using ClinicManagement.Api.BackgroundJobs;
using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Entities.Enums;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Features;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Resources;
using ClinicManagement.Api.Services.Interfaces;
using Hangfire;
using Microsoft.Extensions.Localization;
using Microsoft.FeatureManagement;

namespace ClinicManagement.Api.Services.Classes;

public class AppointmentService(
    IAppointmentRepository appointments,
    IDoctorRepository doctors,
    IGenericRepository<Patient> patients,
    IHolidayService holidays,
    IBackgroundJobClient backgroundJobs,
    IFeatureManager features,
    IStringLocalizer<SharedResource> localizer,
    ILogger<AppointmentService> logger) : IAppointmentService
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
            Reject($"Clinic '{doctor.Clinic.Name}' is inactive and can't take new bookings.", dto);

        if (await holidays.IsPublicHolidayAsync(DateOnly.FromDateTime(dto.StartTime), ct))    // BR-14
            Reject("The clinic is closed on public holidays.", dto);

        var end = dto.StartTime.AddMinutes(dto.DurationMinutes);
        if (await appointments.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))   // BR-12
            Reject("The doctor already has an appointment at this time.", dto);

        if (await appointments.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct)) // BR-13
            Reject("The patient already has an appointment at this time.", dto);

        var appointment = dto.ToEntity();
        await appointments.AddAsync(appointment, ct);

        logger.LogInformation("Appointment {AppointmentId} booked for patient {PatientId} with doctor {DoctorId} at {StartTime}",
            appointment.Id, appointment.PatientId, appointment.DoctorId, appointment.StartTime);

        var booked = (await appointments.GetByIdWithDetailsAsync(appointment.Id, ct))!;

        // FR-S4: only queue the job — the request never waits for SMTP (NFR-13).
        // NFR-14: the flag can switch emails off without a release.
        if (!string.IsNullOrWhiteSpace(booked.Patient.Email)
            && await features.IsEnabledAsync(FeatureFlags.AppointmentEmails))
            backgroundJobs.Enqueue<AppointmentEmailJobs>(j => j.SendConfirmationAsync(booked.Id, CancellationToken.None));

        return booked.ToDto();
    }

    // Staff can resend a confirmation (e.g. the patient deleted it). Only reachable while the flag is on.
    public async Task<bool> ResendConfirmationAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointments.GetByIdWithDetailsAsync(id, ct);
        if (appointment is null) return false;

        if (appointment.Status != AppointmentStatus.Scheduled)
            throw new ConflictException(localizer["AppointmentNotScheduled"]);

        if (string.IsNullOrWhiteSpace(appointment.Patient.Email))
            throw new ConflictException(localizer["PatientHasNoEmail"]);

        backgroundJobs.Enqueue<AppointmentEmailJobs>(j => j.SendConfirmationAsync(id, CancellationToken.None));
        return true;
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

        logger.LogInformation("Appointment {AppointmentId} cancelled", id);
        return true;
    }

    // BR-16: only a Scheduled appointment, and only after it started. BR-18: final statuses never change.
    public async Task<bool> CompleteAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointments.GetByIdAsync(id, ct);
        if (appointment is null) return false;

        if (appointment.Status != AppointmentStatus.Scheduled)
            RefuseComplete(id, $"the appointment is already {appointment.Status}");

        if (appointment.StartTime > DateTime.Now)
            RefuseComplete(id, "the appointment hasn't started yet");

        appointment.Status = AppointmentStatus.Completed;
        await appointments.UpdateAsync(appointment, ct);

        logger.LogInformation("Appointment {AppointmentId} completed", id);
        return true;
    }

    private void RefuseComplete(int id, string reason)
    {
        logger.LogWarning("Complete refused for appointment {AppointmentId}: {Reason}", id, reason);
        throw new ConflictException($"The appointment can't be completed: {reason}.");
    }

    // Logs the rejected booking as a Warning, then throws the 409.
    private void Reject(string reason, CreateAppointmentDto dto)
    {
        logger.LogWarning("Booking rejected for patient {PatientId} with doctor {DoctorId} at {StartTime}: {Reason}",
            dto.PatientId, dto.DoctorId, dto.StartTime, reason);
        throw new ConflictException(reason);
    }
}
