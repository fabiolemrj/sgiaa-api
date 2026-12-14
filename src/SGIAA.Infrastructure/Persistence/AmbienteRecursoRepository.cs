using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Ambientes;

namespace SGIAA.Infrastructure.Persistence;

public class AmbienteRecursoRepository : IAmbienteRecursoRepository
{
    private readonly SgiaaDbContext _db;

    public AmbienteRecursoRepository(SgiaaDbContext db) => _db = db;

    public async Task<IReadOnlyList<Recurso>> ListarPorAmbienteAsync(int ambienteId, CancellationToken ct = default)
        => await _db.AmbienteRecursos
            .AsNoTracking()
            .Where(ar => ar.AmbienteId == ambienteId)
            .Select(ar => ar.Recurso)
            .ToListAsync(ct);

    public Task<bool> AmbienteExisteAsync(int ambienteId, CancellationToken ct = default)
        => _db.Ambientes.AnyAsync(a => a.Id == ambienteId, ct);

    public Task<bool> RecursoExisteAsync(int recursoId, CancellationToken ct = default)
        => _db.Recursos.AnyAsync(r => r.Id == recursoId, ct);

    public async Task VincularAsync(int ambienteId, int recursoId, CancellationToken ct = default)
    {
        if (await _db.AmbienteRecursos.AnyAsync(ar => ar.AmbienteId == ambienteId && ar.RecursoId == recursoId, ct))
        {
            return;
        }

        _db.AmbienteRecursos.Add(new AmbienteRecurso(ambienteId, recursoId));
        await _db.SaveChangesAsync(ct);
    }

    public async Task DesvincularAsync(int ambienteId, int recursoId, CancellationToken ct = default)
    {
        var vinculo = await _db.AmbienteRecursos
            .FirstOrDefaultAsync(ar => ar.AmbienteId == ambienteId && ar.RecursoId == recursoId, ct);

        if (vinculo is null)
        {
            return;
        }

        _db.AmbienteRecursos.Remove(vinculo);
        await _db.SaveChangesAsync(ct);
    }
}
