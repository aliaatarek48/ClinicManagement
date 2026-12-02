using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.DTOs.Patients;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Resources;
using ClinicManagement.Api.Services.Interfaces;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Services.Classes;

// The generic repository has every query Patients needs, so no specific repository.
public class PatientService(
    IGenericRepository<Patient> patients,
    IAppointmentRepository appointments,
    IStringLocalizer<SharedResource> localizer) : IPatientService
{
    public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        => (await patients.GetAllAsync(ct)).OrderBy(p => p.FullName).Select(p => p.ToDto());

    public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => (await patients.GetByIdAsync(id, ct))?.ToDto();

    // v2: same repository calls, different mapping.
    public async Task<IEnumerable<PatientV2Dto>> GetAllV2Async(CancellationToken ct = default)
        => (await patients.GetAllAsync(ct)).OrderBy(p => p.FullName).Select(p => p.ToV2Dto());

    public async Task<PatientV2Dto?> GetByIdV2Async(int id, CancellationToken ct = default)
        => (await patients.GetByIdAsync(id, ct))?.ToV2Dto();

    // null = the patient in the URL doesn't exist (404).
    public async Task<IEnumerable<AppointmentDto>?> GetAppointmentsAsync(int id, CancellationToken ct = default)
    {
        if (!await patients.AnyAsync(p => p.Id == id, ct))
            return null;

        return (await appointments.GetByPatientAsync(id, ct)).Select(a => a.ToDto());
    }

    public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
    {
        await EnsureUniquePhoneAsync(dto.Phone, excludeId: null, ct);

        var patient = dto.ToEntity();
        await patients.AddAsync(patient, ct);
        return patient.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
    {
        var patient = await patients.GetByIdAsync(id, ct);
        if (patient is null) return false;

        await EnsureUniquePhoneAsync(dto.Phone, excludeId: id, ct);

        patient.UpdateFrom(dto);
        await patients.UpdateAsync(patient, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var patient = await patients.GetByIdAsync(id, ct);
        if (patient is null) return false;

        if (await appointments.AnyAsync(a => a.PatientId == id, ct))                     // BR-9
            throw new ConflictException(localizer["PatientHasAppointments"]);

        await patients.DeleteAsync(patient, ct);
        return true;
    }

    // BR-8: a patient's phone number is unique.
    private async Task EnsureUniquePhoneAsync(string phone, int? excludeId, CancellationToken ct)
    {
        if (await patients.AnyAsync(p => p.Phone == phone && p.Id != excludeId, ct))
            throw new ConflictException(localizer["PatientPhoneExists", phone]);
    }
}
