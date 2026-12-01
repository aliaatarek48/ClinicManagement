using ClinicManagement.Api.Repositories.Interfaces;

namespace ClinicManagement.Api.BackgroundJobs;

// A plain class: Hangfire creates a DI scope for every run, so the scoped repository is injected directly.
public class NoShowJob(IAppointmentRepository appointments, ILogger<NoShowJob> logger)
{
    // BR-17: every Scheduled appointment that already ended becomes No-Show.
    // Hangfire passes its own token here, so a shutdown stops the job cleanly.
    public async Task RunAsync(CancellationToken ct)
    {
        var count = await appointments.MarkNoShowAsync(DateTime.Now, ct);
        logger.LogInformation("{Count} appointments marked No-Show", count);
    }
}
