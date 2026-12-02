namespace ClinicManagement.Api.Settings;

// Bound from the "BackgroundJobs" section. Cron: minute hour day month weekday.
public class BackgroundJobSettings
{
    public string NoShowCron { get; set; } = "0 21 * * *";      // every day at 21:00, after the clinics close
    public string ReminderCron { get; set; } = "0 18 * * *";    // every day at 18:00: reminders for tomorrow
}
