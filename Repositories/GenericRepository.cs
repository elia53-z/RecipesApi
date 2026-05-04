using Microsoft.EntityFrameworkCore;
using RecipesApi.Database;

namespace RecipesApi.Repositories;

public class GenericRepository<TEntity, TKey>(AppDbContext db)
    : IGenericRepository<TEntity, TKey>
    where TEntity : class
{
    protected readonly AppDbContext Db = db;
    protected readonly DbSet<TEntity> Set = db.Set<TEntity>();

    public virtual async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        => await Set.FindAsync([id], ct);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await Set.AsNoTracking().ToListAsync(ct);

    public virtual async Task<TEntity> CreateAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Add(entity);
        await Db.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Update(entity);
        await Db.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task DeleteAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Remove(entity);
        await Db.SaveChangesAsync(ct);
    }
}