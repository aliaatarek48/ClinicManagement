using System.Linq.Expressions;
using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Repositories.Classes;

public class GenericRepository<TEntity>(ClinicDbContext dbContext) : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly ClinicDbContext DbContext = dbContext;
    protected readonly DbSet<TEntity> Set = dbContext.Set<TEntity>();

    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await Set.AsNoTracking().ToListAsync(ct);

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        => await Set.FindAsync([id], ct);

    public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Set.FirstOrDefaultAsync(predicate, ct);

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Set.AnyAsync(predicate, ct);

    public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Add(entity);
        return await DbContext.SaveChangesAsync(ct);
    }

    public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Update(entity);
        return await DbContext.SaveChangesAsync(ct);
    }

    public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Remove(entity);
        return await DbContext.SaveChangesAsync(ct);
    }
}
