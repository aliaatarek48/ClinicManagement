using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace ClinicManagement.Api.Services.Classes;

public class DoctorService(
    IDoctorRepository doctors,
    IGenericRepository<Clinic> clinics,
    IAppointmentRepository appointments,
    IMemoryCache cache,
    ILogger<DoctorService> logger) : IDoctorService
{
    public const string DoctorsKey = "doctors:all";   // ClinicService also clears it (clinic names)

    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(DoctorsKey, out List<DoctorDto>? cached))
        {
            logger.LogDebug("Doctor list cache hit");
            return cached!;
        }

        logger.LogDebug("Doctor list cache miss");
        var list = (await doctors.GetAllWithClinicAsync(ct)).Select(d => d.ToDto()).ToList();
        cache.Set(DoctorsKey, list, TimeSpan.FromMinutes(10));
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
        cache.Remove(DoctorsKey);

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
        cache.Remove(DoctorsKey);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctors.GetByIdAsync(id, ct);
        if (doctor is null) return false;

        if (await appointments.HasUpcomingForDoctorAsync(id, DateTime.Now, ct))        // BR-6
            throw new ConflictException("The doctor has upcoming appointments and can't be removed.");

        if (await appointments.AnyAsync(a => a.DoctorId == id, ct))
            throw new ConflictException("The doctor has past appointments that are kept as history.");

        await doctors.DeleteAsync(doctor, ct);
        cache.Remove(DoctorsKey);
        return true;
    }

    private async Task EnsureClinicCanTakeDoctorsAsync(int clinicId, CancellationToken ct)
    {
        var clinic = await clinics.GetByIdAsync(clinicId, ct)
            ?? throw new BadRequestException($"Clinic {clinicId} does not exist.");

        if (!clinic.IsActive)
            throw new ConflictException($"Clinic '{clinic.Name}' is inactive and can't take new doctors.");
    }

    private async Task EnsureUniqueContactAsync(string email, string phone, int? excludeId, CancellationToken ct)
    {
        if (await doctors.AnyAsync(d => d.Email == email && d.Id != excludeId, ct))
            throw new ConflictException($"A doctor with the email '{email}' already exists.");

        if (await doctors.AnyAsync(d => d.Phone == phone && d.Id != excludeId, ct))
            throw new ConflictException($"A doctor with the phone '{phone}' already exists.");
    }
}
