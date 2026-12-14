using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Calendario;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Persistence;

public class CalendarioQueryRepository : ICalendarioQueryRepository
{
    private readonly SgiaaDbContext _db;

    public CalendarioQueryRepository(SgiaaDbContext db) => _db = db;

    public Task<Disciplina?> ObterDisciplinaAsync(int disciplinaId, CancellationToken ct = default)
        => _db.Disciplinas.FirstOrDefaultAsync(d => d.Id == disciplinaId, ct);

    public Task<Instrutor?> ObterInstrutorAsync(int instrutorId, CancellationToken ct = default)
        => _db.Instrutores.FirstOrDefaultAsync(i => i.Id == instrutorId, ct);

    public Task<Ambiente?> ObterAmbienteAsync(int ambienteId, CancellationToken ct = default)
        => _db.Ambientes.FirstOrDefaultAsync(a => a.Id == ambienteId, ct);

    public Task<Turma?> ObterTurmaAsync(int turmaId, CancellationToken ct = default)
        => _db.Turmas.FirstOrDefaultAsync(t => t.Id == turmaId, ct);

    public Task<StatusAptidao?> ObterAptidaoAsync(int instrutorId, int disciplinaId, CancellationToken ct = default)
        => _db.InstrutorDisciplinaAptidoes
            .Where(x => x.InstrutorId == instrutorId && x.DisciplinaId == disciplinaId)
            .Select(x => (StatusAptidao?)x.Status)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<InstrutorDisponibilidade>> ObterDisponibilidadesAsync(int instrutorId, CancellationToken ct = default)
        => await _db.InstrutorDisponibilidades
            .AsNoTracking()
            .Where(d => d.InstrutorId == instrutorId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Encontro>> ObterEncontrosInstrutorAsync(int instrutorId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
        => await _db.Encontros
            .AsNoTracking()
            .Where(e => e.InstrutorId == instrutorId && e.Data >= dataInicio && e.Data <= dataFim)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Encontro>> ObterEncontrosAmbienteAsync(int ambienteId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
        => await _db.Encontros
            .AsNoTracking()
            .Where(e => e.AmbienteId == ambienteId && e.Data >= dataInicio && e.Data <= dataFim)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<FeriadoRecesso>> ObterFeriadosAsync(DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
        => await _db.FeriadosRecessos
            .AsNoTracking()
            .Where(f => f.DataInicio <= dataFim && (f.DataFim == null ? f.DataInicio >= dataInicio : f.DataFim >= dataInicio))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Disciplina>> ObterDisciplinasPorCursoAsync(int cursoId, CancellationToken ct = default)
        => await _db.Disciplinas
            .AsNoTracking()
            .Where(d => d.Modulo.CursoId == cursoId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<DisciplinaSequencia>> ObterSequenciasPorCursoAsync(int cursoId, CancellationToken ct = default)
        => await _db.DisciplinaSequencias
            .AsNoTracking()
            .Where(s => s.CursoId == cursoId)
            .ToListAsync(ct);
}
