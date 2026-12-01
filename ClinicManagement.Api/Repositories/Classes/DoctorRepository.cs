using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Repositories.Classes;

public class DoctorRepository(ClinicDbContext dbContext)
    : GenericRepository<Doctor>(dbContext), IDoctorRepository
{
    public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        => await Set.AsNoTracking()
                    .Include(d => d.Clinic)
                    .OrderBy(d => d.FullName)
                    .ToListAsync(ct);

    public Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        => Set.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<IEnumerable<Doctor>> GetByClinicAsync(int clinicId, CancellationToken ct = default)
        => await Set.AsNoTracking()
                    .Include(d => d.Clinic)
                    .Where(d => d.ClinicId == clinicId)
                    .OrderBy(d => d.FullName)
                    .ToListAsync(ct);
}
