using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicManagement.Api.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.DataSeeding;

public static class ClinicDataSeeder
{
    public static async Task SeedAsync(ClinicDbContext dbContext, string filesPath, ILogger logger,
        bool isDevelopment, CancellationToken ct = default)
    {
        if (!await dbContext.Clinics.AnyAsync(ct))
        {
            var clinics = LoadFromJson<Entities.Clinic>(filesPath, "clinics.json");
            dbContext.Clinics.AddRange(clinics);
            logger.LogInformation("Seeded {Count} clinics", clinics.Count);
        }

        if (!await dbContext.Doctors.AnyAsync(ct))
        {
            var doctors = LoadFromJson<Entities.Doctor>(filesPath, "doctors.json");
            dbContext.Doctors.AddRange(doctors);
            logger.LogInformation("Seeded {Count} doctors", doctors.Count);
        }

        if (!await dbContext.Patients.AnyAsync(ct))
        {
            var patients = LoadFromJson<Entities.Patient>(filesPath, "patients.json");
            dbContext.Patients.AddRange(patients);
            logger.LogInformation("Seeded {Count} patients", patients.Count);
        }

        if (dbContext.ChangeTracker.HasChanges())
            await dbContext.SaveChangesAsync(ct);

        // Development only: past and next-day appointments for the No-Show job and reminders.
        if (isDevelopment && !await dbContext.Appointments.AnyAsync(ct))
        {
            var today = DateTime.Today;
            var appointments = LoadFromJson<DevAppointmentSeed>(filesPath, "appointments.dev.json")
                .Select(s =>
                {
                    var start = today.AddDays(s.DayOffset).Add(s.Time.ToTimeSpan());
                    return new Entities.Appointment
                    {
                        PatientId = s.PatientId,
                        DoctorId = s.DoctorId,
                        StartTime = start,
                        EndTime = start.AddMinutes(s.DurationMinutes),
                        Status = s.Status,
                        Reason = s.Reason
                    };
                }).ToList();

            dbContext.Appointments.AddRange(appointments);
            await dbContext.SaveChangesAsync(ct);
            logger.LogInformation("Seeded {Count} development appointments", appointments.Count);
        }
    }

    private static List<T> LoadFromJson<T>(string folder, string fileName)
    {
        var path = Path.Combine(folder, fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Seed file not found: {path}");

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());

        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
    }
}
