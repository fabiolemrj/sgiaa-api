using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

/// <summary>Reorganização inteligente do calendário: prévia consolidada e confirmação transacional.</summary>
public class CalendarReorganizationService : ICalendarReorganizationService
{
    private readonly ICalendarGenerationService _geracao;
    private readonly IRepository<Programacao> _programacoes;
    private readonly IReorganizacaoRepository _reorganizacao;
    private readonly IAuditoriaService _auditoria;

    public CalendarReorganizationService(
        ICalendarGenerationService geracao,
        IRepository<Programacao> programacoes,
        IReorganizacaoRepository reorganizacao,
        IAuditoriaService auditoria)
    {
        _geracao = geracao;
        _programacoes = programacoes;
        _reorganizacao = reorganizacao;
        _auditoria = auditoria;
    }

    public async Task<PreviaReorganizacaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default)
    {
        var recalculo = await _geracao.RecalcularPreviaAsync(programacaoId, ct);
        var removidos = await _reorganizacao.ObterFuturosAsync(programacaoId, ct);

        return new PreviaReorganizacaoResponse(
            recalculo.Completa,
            removidos.Select(EncontroResponse.De).ToList(),
            recalculo.EncontrosFuturos,
            recalculo.EncontrosRealizadosPreservados,
            recalculo.Avisos,
            recalculo.Erros);
    }

    public async Task<ConfirmacaoReorganizacaoResponse> ConfirmarAsync(int programacaoId, CancellationToken ct = default)
    {
        var programacao = await _programacoes.ObterPorIdAsync(programacaoId, ct)
            ?? throw new NaoEncontradoException("Programação");

        var recalculo = await _geracao.RecalcularPreviaAsync(programacaoId, ct);

        if (recalculo.Erros.Count > 0)
        {
            throw new ConflitoException("A reorganização não pode ser confirmada: " + string.Join(" ", recalculo.Erros));
        }

        if (!recalculo.Completa)
        {
            throw new ConflitoException("A reorganização não pode ser confirmada: período insuficiente para a carga horária.");
        }

        var novos = recalculo.EncontrosFuturos
            .Select(item => new Encontro(
                programacao.Id,
                item.Data,
                item.HoraInicio,
                item.HoraFim,
                item.DuracaoMinutos,
                programacao.InstrutorId,
                programacao.AmbienteId))
            .ToList();

        var removidos = await _reorganizacao.SubstituirFuturosAsync(programacao.Id, novos, ct);

        await _auditoria.RegistrarAsync(new AuditoriaEvento(
            "Agenda",
            "Reorganizar",
            OrigemOperacao.Web,
            entidade: "Programacao",
            registroId: programacao.Id.ToString(),
            resultado: "Sucesso"), ct);

        return new ConfirmacaoReorganizacaoResponse(programacao.Id, removidos, novos.Count);
    }
}
