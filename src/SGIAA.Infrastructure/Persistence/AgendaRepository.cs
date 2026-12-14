using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Agenda;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Persistence;

public class AgendaRepository : IAgendaRepository
{
    private readonly SgiaaDbContext _db;

    public AgendaRepository(SgiaaDbContext db) => _db = db;

    public async Task<IReadOnlyList<Encontro>> ConsultarAsync(
        DateOnly? dataInicio,
        DateOnly? dataFim,
        int? cursoId,
        int? disciplinaId,
        int? instrutorId,
        int? turmaId,
        CancellationToken ct = default)
    {
        var query = _db.Encontros
            .AsNoTracking()
            .Include(e => e.Programacao).ThenInclude(p => p.Curso)
            .Include(e => e.Programacao).ThenInclude(p => p.Disciplina)
            .Include(e => e.Programacao).ThenInclude(p => p.Turma)
            .Include(e => e.Instrutor)
            .Include(e => e.Ambiente)
            .AsQueryable();

        if (dataInicio.HasValue)
        {
            query = query.Where(e => e.Data >= dataInicio.Value);
        }

        if (dataFim.HasValue)
        {
            query = query.Where(e => e.Data <= dataFim.Value);
        }

        if (cursoId.HasValue)
        {
            query = query.Where(e => e.Programacao.CursoId == cursoId.Value);
        }

        if (disciplinaId.HasValue)
        {
            query = query.Where(e => e.Programacao.DisciplinaId == disciplinaId.Value);
        }

        if (instrutorId.HasValue)
        {
            query = query.Where(e => e.InstrutorId == instrutorId.Value);
        }

        if (turmaId.HasValue)
        {
            query = query.Where(e => e.Programacao.TurmaId == turmaId.Value);
        }

        return await query.ToListAsync(ct);
    }
}
