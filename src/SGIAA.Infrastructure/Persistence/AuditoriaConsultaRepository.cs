using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Domain.Audit;

namespace SGIAA.Infrastructure.Persistence;

public class AuditoriaConsultaRepository : IAuditoriaConsultaRepository
{
    private readonly SgiaaDbContext _db;

    public AuditoriaConsultaRepository(SgiaaDbContext db) => _db = db;

    public async Task<(IReadOnlyList<AuditoriaEvento> Itens, int TotalItens)> ListarAsync(
        AuditoriaFiltro filtro,
        int pagina,
        int tamanhoPagina,
        CancellationToken ct = default)
    {
        var query = _db.AuditoriaEventos.AsNoTracking().AsQueryable();

        if (filtro.Modulo is not null)
        {
            query = query.Where(a => a.Modulo == filtro.Modulo);
        }

        if (filtro.Operacao is not null)
        {
            query = query.Where(a => a.Operacao == filtro.Operacao);
        }

        if (filtro.UsuarioId.HasValue)
        {
            query = query.Where(a => a.UsuarioId == filtro.UsuarioId.Value);
        }

        if (filtro.Entidade is not null)
        {
            query = query.Where(a => a.Entidade == filtro.Entidade);
        }

        if (filtro.RegistroId is not null)
        {
            query = query.Where(a => a.RegistroId == filtro.RegistroId);
        }

        if (filtro.Resultado is not null)
        {
            query = query.Where(a => a.Resultado == filtro.Resultado);
        }

        if (filtro.Origem.HasValue)
        {
            query = query.Where(a => a.Origem == filtro.Origem.Value);
        }

        if (filtro.DataInicioUtc.HasValue)
        {
            query = query.Where(a => a.DataHoraUtc >= filtro.DataInicioUtc.Value);
        }

        if (filtro.DataFimUtc.HasValue)
        {
            query = query.Where(a => a.DataHoraUtc <= filtro.DataFimUtc.Value);
        }

        var totalItens = await query.CountAsync(ct);

        var itens = await query
            .OrderByDescending(a => a.DataHoraUtc)
            .ThenByDescending(a => a.Id)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(ct);

        return (itens, totalItens);
    }
}
