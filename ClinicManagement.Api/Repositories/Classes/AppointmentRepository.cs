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
