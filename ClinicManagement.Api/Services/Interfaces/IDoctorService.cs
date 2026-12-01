using ClinicManagement.Api.DTOs.Doctors;

namespace ClinicManagement.Api.Services.Interfaces;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
    Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<DoctorV2Dto>> GetAllV2Async(CancellationToken ct = default);
    Task<DoctorV2Dto?> GetByIdV2Async(int id, CancellationToken ct = default);
    Task<IEnumerable<DoctorDto>?> GetByClinicAsync(int clinicId, CancellationToken ct = default);
    Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
