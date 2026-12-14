using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Common;

namespace SGIAA.Infrastructure.Persistence;

public class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly SgiaaDbContext _db;
    private readonly DbSet<T> _set;

    public EfRepository(SgiaaDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public Task<T?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => _set.FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<T>> ListarAsync(CancellationToken ct = default)
        => await _set.AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<T>> ListarAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => await _set.AsNoTracking().Where(predicate).ToListAsync(ct);

    public async Task<T> AdicionarAsync(T entity, CancellationToken ct = default)
    {
        await _set.AddAsync(entity, ct);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task AdicionarVariosAsync(IEnumerable<T> entities, CancellationToken ct = default)
    {
        await _set.AddRangeAsync(entities, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task RemoverAsync(T entity, CancellationToken ct = default)
    {
        _set.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public Task SalvarAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
