using System.Net;
using ClinicManagement.Api.DTOs.Emails;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Services.Classes;

// Builds the two appointment emails. The appointment must include Patient and Doctor.Clinic.
public static class AppointmentEmails
{
    public static EmailMessage Confirmation(Appointment a) => new(
        a.Patient.Email!,
        "Your appointment is confirmed",
        Layout("Appointment confirmed", a, "We look forward to seeing you."));

    public static EmailMessage Reminder(Appointment a) => new(
        a.Patient.Email!,
        "Reminder: your appointment is tomorrow",
        Layout("See you tomorrow", a, "If you can't come, please call the clinic to cancel."));

    private static string Layout(string title, Appointment a, string note)
    {
        var name = WebUtility.HtmlEncode(a.Patient.FullName);
        var doctor = WebUtility.HtmlEncode(a.Doctor.FullName);
        var clinic = WebUtility.HtmlEncode(a.Doctor.Clinic.Name);
        var location = WebUtility.HtmlEncode(a.Doctor.Clinic.Location);
        return $"""
            <div style="font-family:Segoe UI,Arial,sans-serif;max-width:520px">
              <h2 style="color:#1B2A8A">{title}</h2>
              <p>Hi {name},</p>
              <p><b>{a.StartTime:dddd d MMMM yyyy} at {a.StartTime:HH:mm}</b><br>
                 {doctor} · {clinic} ({location})</p>
              <p style="color:#5F6B7A">{note}</p>
            </div>
            """;
    }
}
