using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Repositories.Interfaces;

public interface IDoctorRepository : IGenericRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
    Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<Doctor>> GetByClinicAsync(int clinicId, CancellationToken ct = default);
}
