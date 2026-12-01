namespace ClinicManagement.Api.Settings;

// PROVIDED for the Session 5 task. Bound from the "Email" section; the password lives in User Secrets.
public class EmailSettings
{
    public string Host { get; set; } = null!;
    public int Port { get; set; }
    public string SenderEmail { get; set; } = null!;
    public string SenderName { get; set; } = null!;
    public string? UserName { get; set; }
    public string? Password { get; set; }
}
