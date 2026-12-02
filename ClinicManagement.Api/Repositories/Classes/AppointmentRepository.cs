using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Entities.Enums;
using ClinicManagement.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Repositories.Classes;

public class AppointmentRepository(ClinicDbContext dbContext)
    : GenericRepository<Appointment>(dbContext), IAppointmentRepository
{
    // Two appointments overlap when each starts before the other ends. Only Scheduled ones count.
    public Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        => Set.AnyAsync(a => a.DoctorId == doctorId
                          && a.Status == AppointmentStatus.Scheduled
                          && a.StartTime < end
                          && start < a.EndTime, ct);

    // BR-13: the same overlap rule, for the patient.
    public Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
        => Set.AnyAsync(a => a.PatientId == patientId
                          && a.Status == AppointmentStatus.Scheduled
                          && a.StartTime < end
                          && start < a.EndTime, ct);

    // FR-P6: past and upcoming, newest first.
    public async Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId, CancellationToken ct = default)
        => await WithDetails().AsNoTracking()
                              .Where(a => a.PatientId == patientId)
                              .OrderByDescending(a => a.StartTime)
                              .ToListAsync(ct);

    // BR-6: only upcoming Scheduled appointments block removing a doctor.
    public Task<bool> HasUpcomingForDoctorAsync(int doctorId, DateTime now, CancellationToken ct = default)
        => Set.AnyAsync(a => a.DoctorId == doctorId
                          && a.Status == AppointmentStatus.Scheduled
                          && a.StartTime > now, ct);

    // Scheduled appointments on that day, for patients with an email, not reminded yet.
    public Task<List<Appointment>> GetDueRemindersAsync(DateOnly day, CancellationToken ct = default)
    {
        var from = day.ToDateTime(TimeOnly.MinValue);
        var to = from.AddDays(1);
        return WithDetails()
            .Where(a => a.Status == AppointmentStatus.Scheduled
                     && a.StartTime >= from && a.StartTime < to
                     && a.Patient.Email != null && a.Patient.Email != ""
                     && a.ReminderSentAt == null)
            .ToListAsync(ct);
    }

    // BR-17: one UPDATE statement for every Scheduled appointment that already ended.
    public Task<int> MarkNoShowAsync(DateTime now, CancellationToken ct = default)
        => Set.Where(a => a.Status == AppointmentStatus.Scheduled && a.EndTime < now)
              .ExecuteUpdateAsync(s => s.SetProperty(a => a.Status, AppointmentStatus.NoShow), ct);

    public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
    {
        var query = WithDetails().AsNoTracking();

        if (doctorId is not null)
            query = query.Where(a => a.DoctorId == doctorId);

        if (date is not null)
        {
            var from = date.Value.ToDateTime(TimeOnly.MinValue);
            var to = from.AddDays(1);
            query = query.Where(a => a.StartTime >= from && a.StartTime < to);
        }

        return await query.OrderBy(a => a.StartTime).ToListAsync(ct);
    }

    public Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        => WithDetails().FirstOrDefaultAsync(a => a.Id == id, ct);

    private IQueryable<Appointment> WithDetails()
        => Set.Include(a => a.Patient)
              .Include(a => a.Doctor).ThenInclude(d => d.Clinic);
}
