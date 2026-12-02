using System.Globalization;
using System.Net;
using ClinicManagement.Api.DTOs.Emails;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Localization;
using ClinicManagement.Api.Resources;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Services.Classes;

// Builds the two appointment emails in the CURRENT culture — the email jobs set it to the
// patient's preferred language first. The appointment must include Patient and Doctor.Clinic.
public static class AppointmentEmails
{
    public static EmailMessage Confirmation(Appointment a, IStringLocalizer<SharedResource> text) => new(
        a.Patient.Email!,
        text["EmailConfirmationSubject"],
        Layout(text["EmailConfirmationTitle"], a, text["EmailConfirmationNote"], text));

    public static EmailMessage Reminder(Appointment a, IStringLocalizer<SharedResource> text) => new(
        a.Patient.Email!,
        text["EmailReminderSubject"],
        Layout(text["EmailReminderTitle"], a, text["EmailReminderNote"], text));

    private static string Layout(string title, Appointment a, string note, IStringLocalizer<SharedResource> text)
    {
        // ar-EG for dates: Arabic month names with the Gregorian calendar
        var dates = SupportedCultures.IsArabic ? CultureInfo.GetCultureInfo("ar-EG") : CultureInfo.GetCultureInfo("en-US");
        var direction = SupportedCultures.IsArabic ? "rtl" : "ltr";

        var greeting = WebUtility.HtmlEncode(text["EmailGreeting", a.Patient.FullName]);
        var when = WebUtility.HtmlEncode(text["EmailWhen",
            a.StartTime.ToString("dddd d MMMM yyyy", dates), a.StartTime.ToString("HH:mm", dates)]);
        var doctor = WebUtility.HtmlEncode(SupportedCultures.Pick(a.Doctor.FullName, a.Doctor.FullNameAr));
        var clinic = WebUtility.HtmlEncode(SupportedCultures.Pick(a.Doctor.Clinic.Name, a.Doctor.Clinic.NameAr));
        var location = WebUtility.HtmlEncode(a.Doctor.Clinic.Location);

        return $"""
            <div dir="{direction}" style="font-family:Segoe UI,Tahoma,Arial,sans-serif;max-width:520px">
              <h2 style="color:#1B2A8A">{WebUtility.HtmlEncode(title)}</h2>
              <p>{greeting}</p>
              <p><b>{when}</b><br>
                 {doctor} · {clinic} ({location})</p>
              <p style="color:#5F6B7A">{WebUtility.HtmlEncode(note)}</p>
            </div>
            """;
    }
}
