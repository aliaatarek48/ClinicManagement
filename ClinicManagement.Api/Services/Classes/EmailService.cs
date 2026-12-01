using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ClinicManagement.Api.Services.Classes;

// PROVIDED for the Session 5 task — the same idea as MailService in the MVC course.
// Locally it talks to smtp4dev, so no real email leaves your machine.
public class EmailService(IOptions<EmailSettings> options) : IEmailService
{
    private readonly EmailSettings _settings = options.Value;

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        // 1) Build the message: From, To, Subject, HTML body
        var message = new MimeMessage { Subject = subject };
        message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Body = new TextPart("html") { Text = htmlBody };

        // 2) SMTP: Connect -> (Authenticate) -> Send -> Disconnect
        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTlsWhenAvailable, ct);

        if (!string.IsNullOrEmpty(_settings.Password))   // smtp4dev needs no login
            await smtp.AuthenticateAsync(_settings.UserName ?? _settings.SenderEmail, _settings.Password, ct);

        await smtp.SendAsync(message, ct);
        await smtp.DisconnectAsync(true, ct);
    }
}
