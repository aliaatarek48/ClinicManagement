using System.Globalization;
using ClinicManagement.Api.DTOs.Emails;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Features;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Resources;
using ClinicManagement.Api.Services.Classes;
using ClinicManagement.Api.Services.Interfaces;
using Hangfire;
using Microsoft.Extensions.Localization;
using Microsoft.FeatureManagement;

namespace ClinicManagement.Api.BackgroundJobs;

// Appointment emails as Hangfire jobs. A failed send throws, so Hangfire retries it and the failure
// is recorded in the dashboard — the booking itself is never affected (BR-23).
public class AppointmentEmailJobs(
    IAppointmentRepository appointments,
    IEmailService emailService,
    IBackgroundJobClient backgroundJobs,
    IFeatureManager features,
    IStringLocalizer<SharedResource> text,
    ILogger<AppointmentEmailJobs> logger)
{
    // FR-S4: queued by AppointmentService right after a booking (fire-and-forget).
    [AutomaticRetry(Attempts = 3)]
    public async Task SendConfirmationAsync(int appointmentId, CancellationToken ct)
    {
        var appointment = await appointments.GetByIdWithDetailsAsync(appointmentId, ct);
        if (appointment is null || string.IsNullOrWhiteSpace(appointment.Patient.Email)) return;

        var message = InPatientLanguage(appointment, a => AppointmentEmails.Confirmation(a, text));
        await emailService.SendAsync(message.To, message.Subject, message.Body, ct);
        logger.LogInformation("Confirmation sent for appointment {AppointmentId}", appointmentId);
    }

    // FR-S3: a recurring job. It queues one reminder job per appointment that starts tomorrow.
    public async Task QueueRemindersAsync(CancellationToken ct)
    {
        // Flag off: queue nothing and mark nothing, so the reminders go out once it's back on.
        if (!await features.IsEnabledAsync(FeatureFlags.AppointmentEmails))
        {
            logger.LogInformation("Appointment emails are turned off — no reminders queued");
            return;
        }

        var tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        var due = await appointments.GetDueRemindersAsync(tomorrow, ct);

        foreach (var appointment in due)
        {
            // Mark first: at most one reminder per appointment, however often this job runs.
            appointment.ReminderSentAt = DateTime.Now;
            await appointments.UpdateAsync(appointment, ct);
            backgroundJobs.Enqueue<AppointmentEmailJobs>(j => j.SendReminderAsync(appointment.Id, CancellationToken.None));
        }

        logger.LogInformation("{Count} appointment reminders queued", due.Count);
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task SendReminderAsync(int appointmentId, CancellationToken ct)
    {
        var appointment = await appointments.GetByIdWithDetailsAsync(appointmentId, ct);
        if (appointment is null || string.IsNullOrWhiteSpace(appointment.Patient.Email)) return;

        var message = InPatientLanguage(appointment, a => AppointmentEmails.Reminder(a, text));
        await emailService.SendAsync(message.To, message.Subject, message.Body, ct);
        logger.LogInformation("Reminder sent for appointment {AppointmentId}", appointmentId);
    }

    // Hangfire runs a job in the culture of the request that queued it. An email must use the
    // patient's language instead (BR-25), so switch the culture while the message is built.
    private static EmailMessage InPatientLanguage(Appointment appointment, Func<Appointment, EmailMessage> build)
    {
        var (culture, uiCulture) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            var patientCulture = CultureInfo.GetCultureInfo(appointment.Patient.PreferredLanguage);
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = patientCulture;
            return build(appointment);
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (culture, uiCulture);
        }
    }
}
