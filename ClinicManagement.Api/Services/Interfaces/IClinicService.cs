using ClinicManagement.Api.DTOs.Clinics;

namespace ClinicManagement.Api.Services.Interfaces;

public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
    Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default);
    Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
