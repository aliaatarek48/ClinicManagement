using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace ClinicManagement.Api.Services.Classes;

public class ClinicService(
    IGenericRepository<Clinic> clinics,
    IDoctorRepository doctors,
    IMemoryCache cache) : IClinicService
{
    private const string ClinicsKey = "clinics:all";

    // Read on every page of the public website, changed a few times a month: cache the DTOs.
    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        => (await cache.GetOrCreateAsync(ClinicsKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return (await clinics.GetAllAsync(ct)).Select(c => c.ToDto()).ToList();
        }))!;

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => (await clinics.GetByIdAsync(id, ct))?.ToDto();

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
    {
        if (await clinics.AnyAsync(c => c.Name == dto.Name, ct))
            throw new ConflictException($"A clinic named '{dto.Name}' already exists.");

        var clinic = dto.ToEntity();
        await clinics.AddAsync(clinic, ct);

        cache.Remove(ClinicsKey);   // after the save: the next read reloads
        return clinic.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        if (await clinics.AnyAsync(c => c.Name == dto.Name && c.Id != id, ct))
            throw new ConflictException($"A clinic named '{dto.Name}' already exists.");

        clinic.UpdateFrom(dto);
        await clinics.UpdateAsync(clinic, ct);

        cache.Remove(ClinicsKey);
        cache.Remove(DoctorService.DoctorsKey);   // doctors show the clinic's name
        return true;
    }

    public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        clinic.IsActive = dto.IsActive;
        await clinics.UpdateAsync(clinic, ct);

        cache.Remove(ClinicsKey);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        if (await doctors.AnyAsync(d => d.ClinicId == id, ct))
            throw new ConflictException($"Clinic '{clinic.Name}' still has doctors. Deactivate it instead.");

        await clinics.DeleteAsync(clinic, ct);

        cache.Remove(ClinicsKey);
        return true;
    }
}
