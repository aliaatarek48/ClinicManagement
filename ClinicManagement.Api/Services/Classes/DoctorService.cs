using ClinicManagement.Api.DTOs.Doctors;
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

public class DoctorService(
    IDoctorRepository doctors,
    IGenericRepository<Clinic> clinics,
    IAppointmentRepository appointments,
    IMemoryCache cache,
    IStringLocalizer<SharedResource> localizer,
    ILogger<DoctorService> logger) : IDoctorService
{
    private static string DoctorsKey(string culture) => $"doctors:all:{culture}";

    // ClinicService calls it too: doctors show the clinic's name.
    public static void ClearCache(IMemoryCache cache)
    {
        foreach (var culture in SupportedCultures.All)
            cache.Remove(DoctorsKey(culture));
    }

    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(DoctorsKey(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName), out List<DoctorDto>? cached))
        {
            logger.LogDebug("Doctor list cache hit");
            return cached!;
        }

        logger.LogDebug("Doctor list cache miss");
        var list = (await doctors.GetAllWithClinicAsync(ct)).Select(d => d.ToDto()).ToList();
        cache.Set(DoctorsKey(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName), list, TimeSpan.FromMinutes(10));
        return list;
    }

    public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => (await doctors.GetByIdWithClinicAsync(id, ct))?.ToDto();

    // v2: same repository calls, different mapping.
    public async Task<IEnumerable<DoctorV2Dto>> GetAllV2Async(CancellationToken ct = default)
        => (await doctors.GetAllWithClinicAsync(ct)).Select(d => d.ToV2Dto());

    public async Task<DoctorV2Dto?> GetByIdV2Async(int id, CancellationToken ct = default)
        => (await doctors.GetByIdWithClinicAsync(id, ct))?.ToV2Dto();

    // null = the clinic in the URL doesn't exist (404); an empty list = a clinic with no doctors.
    public async Task<IEnumerable<DoctorDto>?> GetByClinicAsync(int clinicId, CancellationToken ct = default)
    {
        if (!await clinics.AnyAsync(c => c.Id == clinicId, ct))
            return null;

        return (await doctors.GetByClinicAsync(clinicId, ct)).Select(d => d.ToDto());
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        await EnsureClinicCanTakeDoctorsAsync(dto.ClinicId, ct);
        await EnsureUniqueContactAsync(dto.Email, dto.Phone, excludeId: null, ct);

        var doctor = dto.ToEntity();
        await doctors.AddAsync(doctor, ct);
        ClearCache(cache);

        return (await doctors.GetByIdWithClinicAsync(doctor.Id, ct))!.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await doctors.GetByIdAsync(id, ct);
        if (doctor is null) return false;

        if (dto.ClinicId != doctor.ClinicId)
            await EnsureClinicCanTakeDoctorsAsync(dto.ClinicId, ct);   // BR-4: moving into a clinic

        await EnsureUniqueContactAsync(dto.Email, dto.Phone, excludeId: id, ct);

        doctor.UpdateFrom(dto);
        await doctors.UpdateAsync(doctor, ct);
        ClearCache(cache);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctors.GetByIdAsync(id, ct);
        if (doctor is null) return false;

        if (await appointments.HasUpcomingForDoctorAsync(id, DateTime.Now, ct))        // BR-6
            throw new ConflictException(localizer["DoctorHasUpcomingAppointments"]);

        if (await appointments.AnyAsync(a => a.DoctorId == id, ct))
            throw new ConflictException(localizer["DoctorHasHistory"]);

        await doctors.DeleteAsync(doctor, ct);
        ClearCache(cache);
        return true;
    }

    private async Task EnsureClinicCanTakeDoctorsAsync(int clinicId, CancellationToken ct)
    {
        var clinic = await clinics.GetByIdAsync(clinicId, ct)
            ?? throw new BadRequestException(localizer["ClinicNotFound", clinicId]);

        if (!clinic.IsActive)
            throw new ConflictException(localizer["ClinicInactiveForDoctors", SupportedCultures.Pick(clinic.Name, clinic.NameAr)]);
    }

    private async Task EnsureUniqueContactAsync(string email, string phone, int? excludeId, CancellationToken ct)
    {
        if (await doctors.AnyAsync(d => d.Email == email && d.Id != excludeId, ct))
            throw new ConflictException(localizer["DoctorEmailExists", email]);

        if (await doctors.AnyAsync(d => d.Phone == phone && d.Id != excludeId, ct))
            throw new ConflictException(localizer["DoctorPhoneExists", phone]);
    }
}
