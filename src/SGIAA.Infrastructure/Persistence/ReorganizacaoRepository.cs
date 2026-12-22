using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Infrastructure.Persistence;

public class ReorganizacaoRepository : IReorganizacaoRepository
{
    private readonly SgiaaDbContext _db;

    public ReorganizacaoRepository(SgiaaDbContext db) => _db = db;

    public async Task<IReadOnlyList<Encontro>> ObterFuturosAsync(int programacaoId, CancellationToken ct = default)
    {
        var encontros = await _db.Encontros
            .AsNoTracking()
            .Where(e => e.ProgramacaoId == programacaoId
                        && e.Situacao != SituacaoEncontro.Realizada
                        && e.Situacao != SituacaoEncontro.Cancelada
                        && !e.Fixo)
            .ToListAsync(ct);

        // Ordenação em memória: o provedor SQLite não ordena por TimeSpan (TimeOnly).
        return encontros
            .OrderBy(e => e.Data).ThenBy(e => e.HoraInicio).ThenBy(e => e.Id)
            .ToList();
    }

    public async Task<ResultadoSubstituicaoEncontros> SubstituirFuturosAsync(
        int programacaoId,
        IReadOnlyList<Encontro> novos,
        int? usuarioId = null,
        CancellationToken ct = default)
    {
        var planejaveis = _db.Encontros
            .Include(e => e.Historico)
            .Where(e => e.ProgramacaoId == programacaoId
                        && e.Situacao != SituacaoEncontro.Realizada
                        && e.Situacao != SituacaoEncontro.Cancelada
                        && !e.Fixo)
            .ToList()
            .OrderBy(e => e.Data).ThenBy(e => e.HoraInicio).ThenBy(e => e.Id)
            .ToList();

        var canceladosPreservados = await _db.Encontros
            .CountAsync(e => e.ProgramacaoId == programacaoId && e.Situacao == SituacaoEncontro.Cancelada, ct);

        var fixadosPreservados = await _db.Encontros
            .CountAsync(e => e.ProgramacaoId == programacaoId
                             && e.Situacao != SituacaoEncontro.Realizada
                             && e.Situacao != SituacaoEncontro.Cancelada
                             && e.Fixo, ct);

        var novosOrdenados = novos.OrderBy(n => n.Data).ThenBy(n => n.HoraInicio).ToList();

        var atualizados = 0;
        var criados = 0;
        var removidos = 0;

        for (var i = 0; i < novosOrdenados.Count; i++)
        {
            var novo = novosOrdenados[i];

            if (i < planejaveis.Count)
            {
                var existente = planejaveis[i];
                if (existente.Data == novo.Data
                    && existente.HoraInicio == novo.HoraInicio
                    && existente.HoraFim == novo.HoraFim
                    && existente.DuracaoMinutos == novo.DuracaoMinutos)
                {
                    continue;
                }

                var anterior = $"{existente.Data:dd/MM/yyyy} {existente.HoraInicio:HH\\:mm}-{existente.HoraFim:HH\\:mm}";
                existente.Remanejar(novo.Data, novo.HoraInicio, novo.HoraFim, novo.DuracaoMinutos);
                existente.RegistrarHistorico(
                    $"Encontro remanejado de {anterior} para {novo.Data:dd/MM/yyyy} {novo.HoraInicio:HH\\:mm}-{novo.HoraFim:HH\\:mm} pela reorganização.",
                    OrigemOperacao.Web,
                    usuarioId);
                atualizados++;
                continue;
            }

            await _db.Encontros.AddAsync(
                new Encontro(programacaoId, novo.Data, novo.HoraInicio, novo.HoraFim, novo.DuracaoMinutos, novo.InstrutorId, novo.AmbienteId),
                ct);
            criados++;
        }

        foreach (var excedente in planejaveis.Skip(novosOrdenados.Count))
        {
            if (excedente.Historico.Count > 0)
            {
                excedente.MarcarCancelada();
                excedente.RegistrarHistorico(
                    "Encontro cancelado pela reorganização: quantidade não prevista na nova grade.",
                    OrigemOperacao.Web,
                    usuarioId);
            }
            else
            {
                _db.Encontros.Remove(excedente);
            }

            removidos++;
        }

        await _db.SaveChangesAsync(ct);

        return new ResultadoSubstituicaoEncontros(atualizados, criados, removidos, canceladosPreservados, fixadosPreservados);
    }
}
