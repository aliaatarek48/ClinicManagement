using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Repositories.Classes;

// The generic repository can't update many rows by a condition, so this one method justifies a specific repository.
public class RefreshTokenRepository(ClinicDbContext dbContext)
    : GenericRepository<RefreshToken>(dbContext), IRefreshTokenRepository
{
    // BR-22: every active sign-in of this user ends — one UPDATE, like MarkNoShowAsync.
    public Task<int> RevokeAllForUserAsync(string userId, DateTime now, CancellationToken ct = default)
        => Set.Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > now)
              .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);
}
