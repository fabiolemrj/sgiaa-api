using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Persistence;

public class ReorganizacaoRepository : IReorganizacaoRepository
{
    private readonly SgiaaDbContext _db;

    public ReorganizacaoRepository(SgiaaDbContext db) => _db = db;

    public async Task<IReadOnlyList<Encontro>> ObterFuturosAsync(int programacaoId, CancellationToken ct = default)
        => await _db.Encontros
            .AsNoTracking()
            .Where(e => e.ProgramacaoId == programacaoId && e.Situacao != SituacaoEncontro.Realizada)
            .ToListAsync(ct);

    public async Task<int> SubstituirFuturosAsync(int programacaoId, IReadOnlyList<Encontro> novos, CancellationToken ct = default)
    {
        var futuros = _db.Encontros
            .Where(e => e.ProgramacaoId == programacaoId && e.Situacao != SituacaoEncontro.Realizada)
            .ToList();

        var removidos = futuros.Count;
        _db.Encontros.RemoveRange(futuros);
        await _db.Encontros.AddRangeAsync(novos, ct);
        await _db.SaveChangesAsync(ct);

        return removidos;
    }
}
