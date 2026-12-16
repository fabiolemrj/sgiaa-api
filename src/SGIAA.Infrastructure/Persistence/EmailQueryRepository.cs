using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Comunicacao;

namespace SGIAA.Infrastructure.Persistence;

public class EmailQueryRepository : IEmailQueryRepository
{
    private readonly SgiaaDbContext _db;

    public EmailQueryRepository(SgiaaDbContext db) => _db = db;

    public Task<Programacao?> ObterProgramacaoCompletaAsync(int programacaoId, CancellationToken ct = default)
        => _db.Programacoes
            .AsNoTracking()
            .Include(p => p.Curso)
            .Include(p => p.Disciplina).ThenInclude(d => d.Modulo)
            .Include(p => p.Turma)
            .Include(p => p.Instrutor)
            .Include(p => p.Ambiente)
            .FirstOrDefaultAsync(p => p.Id == programacaoId, ct);

    public async Task<IReadOnlyList<EmailEnvio>> ListarEnviosAsync(
        int? instrutorId = null,
        int? programacaoId = null,
        CancellationToken ct = default)
    {
        var query = _db.EmailEnvios
            .AsNoTracking()
            .Include(e => e.Instrutor)
            .Include(e => e.UsuarioResponsavel)
            .AsQueryable();

        if (instrutorId.HasValue)
        {
            query = query.Where(e => e.InstrutorId == instrutorId.Value);
        }

        if (programacaoId.HasValue)
        {
            query = query.Where(e => e.ProgramacaoId == programacaoId.Value);
        }

        return await query.ToListAsync(ct);
    }
}
