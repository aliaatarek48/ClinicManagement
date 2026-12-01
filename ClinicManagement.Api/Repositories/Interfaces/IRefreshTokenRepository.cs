using ClinicManagement.Api.Entities.Identity;

namespace ClinicManagement.Api.Repositories.Interfaces;

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    Task<int> RevokeAllForUserAsync(string userId, DateTime now, CancellationToken ct = default);
}
