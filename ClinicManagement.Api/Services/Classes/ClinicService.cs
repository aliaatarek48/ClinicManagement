using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;

namespace ClinicManagement.Api.Services.Classes;

public class ClinicService(IGenericRepository<Clinic> clinics) : IClinicService
{
    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        => (await clinics.GetAllAsync(ct)).Select(c => c.ToDto());

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => (await clinics.GetByIdAsync(id, ct))?.ToDto();

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
    {
        var clinic = dto.ToEntity();
        await clinics.AddAsync(clinic, ct);
        return clinic.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        clinic.UpdateFrom(dto);
        await clinics.UpdateAsync(clinic, ct);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        clinic.IsActive = dto.IsActive;
        await clinics.UpdateAsync(clinic, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        await clinics.DeleteAsync(clinic, ct);
        return true;
    }
}
