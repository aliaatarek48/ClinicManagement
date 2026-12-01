namespace ClinicManagement.Api.Services.Interfaces;

// PROVIDED for the Session 5 task: sends one email. It doesn't queue or retry — that's your job.
public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
}
