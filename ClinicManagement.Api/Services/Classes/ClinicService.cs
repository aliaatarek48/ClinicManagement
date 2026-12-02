using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Localization;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Resources;
using ClinicManagement.Api.Services.Interfaces;
using System.Globalization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Services.Classes;

public class ClinicService(
    IGenericRepository<Clinic> clinics,
    IDoctorRepository doctors,
    IMemoryCache cache,
    IStringLocalizer<SharedResource> localizer) : IClinicService
{
    // The cached DTOs hold names in one language, so the key includes the culture.
    private static string ClinicsKey(string culture) => $"clinics:all:{culture}";

    // Read on every page of the public website, changed a few times a month: cache the DTOs.
    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        => (await cache.GetOrCreateAsync(ClinicsKey(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName), async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return (await clinics.GetAllAsync(ct)).Select(c => c.ToDto()).ToList();
        }))!;

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => (await clinics.GetByIdAsync(id, ct))?.ToDto();

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
    {
        if (await clinics.AnyAsync(c => c.Name == dto.Name, ct))
            throw new ConflictException(localizer["ClinicNameExists", dto.Name]);

        if (await clinics.AnyAsync(c => c.NameAr == dto.NameAr, ct))                   // BR-24
            throw new ConflictException(localizer["ClinicArabicNameExists", dto.NameAr]);

        var clinic = dto.ToEntity();
        await clinics.AddAsync(clinic, ct);

        ClearCache();   // after the save: the next read reloads
        return clinic.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        if (await clinics.AnyAsync(c => c.Name == dto.Name && c.Id != id, ct))
            throw new ConflictException(localizer["ClinicNameExists", dto.Name]);

        if (await clinics.AnyAsync(c => c.NameAr == dto.NameAr && c.Id != id, ct))
            throw new ConflictException(localizer["ClinicArabicNameExists", dto.NameAr]);

        clinic.UpdateFrom(dto);
        await clinics.UpdateAsync(clinic, ct);

        ClearCache();
        DoctorService.ClearCache(cache);   // doctors show the clinic's name
        return true;
    }

    public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        clinic.IsActive = dto.IsActive;
        await clinics.UpdateAsync(clinic, ct);

        ClearCache();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var clinic = await clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        if (await doctors.AnyAsync(d => d.ClinicId == id, ct))
            throw new ConflictException(localizer["ClinicHasDoctors", SupportedCultures.Pick(clinic.Name, clinic.NameAr)]);

        await clinics.DeleteAsync(clinic, ct);

        ClearCache();
        return true;
    }

    private void ClearCache()
    {
        foreach (var culture in SupportedCultures.All)
            cache.Remove(ClinicsKey(culture));
    }
}
