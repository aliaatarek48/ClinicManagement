using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.DTOs.Patients;

namespace ClinicManagement.Api.Services.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
    Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<PatientV2Dto>> GetAllV2Async(CancellationToken ct = default);
    Task<PatientV2Dto?> GetByIdV2Async(int id, CancellationToken ct = default);
    Task<IEnumerable<AppointmentDto>?> GetAppointmentsAsync(int id, CancellationToken ct = default);
    Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
