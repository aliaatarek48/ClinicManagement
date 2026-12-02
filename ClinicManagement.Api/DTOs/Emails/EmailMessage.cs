namespace ClinicManagement.Api.DTOs.Emails;

public record EmailMessage(string To, string Subject, string Body);
