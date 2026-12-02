using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Repositories.Interfaces;

public interface IAppointmentRepository : IGenericRepository<Appointment>
{
    Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);
    Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default);
    Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId, CancellationToken ct = default);
    Task<bool> HasUpcomingForDoctorAsync(int doctorId, DateTime now, CancellationToken ct = default);
    Task<List<Appointment>> GetDueRemindersAsync(DateOnly day, CancellationToken ct = default);
    Task<int> MarkNoShowAsync(DateTime now, CancellationToken ct = default);
    Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
    Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
}
