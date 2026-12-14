using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Calendario;

namespace SGIAA.Application.Agenda;

/// <summary>Gera a prévia de encontros de uma programação sem persistir alterações.</summary>
public class CalendarGenerationService : ICalendarGenerationService
{
    private readonly IRepository<Programacao> _programacoes;
    private readonly ICalendarioQueryRepository _query;
    private readonly ScheduleConflictValidator _conflito;

    public CalendarGenerationService(
        IRepository<Programacao> programacoes,
        ICalendarioQueryRepository query,
        ScheduleConflictValidator conflito)
    {
        _programacoes = programacoes;
        _query = query;
        _conflito = conflito;
    }

    public async Task<PreviaGeracaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default)
    {
        var programacao = await _programacoes.ObterPorIdAsync(programacaoId, ct)
            ?? throw new NaoEncontradoException("Programação");

        var disciplina = await _query.ObterDisciplinaAsync(programacao.DisciplinaId, ct)
            ?? throw new NaoEncontradoException("Disciplina");

        var duracao = WorkloadCalculator.ResolverDuracaoAplicavel(
            disciplina.DuracaoPadraoMinutos,
            disciplina.DuracaoEspecificaMinutos);

        if (duracao <= 0)
        {
            throw new ConflitoException("A disciplina não possui duração de encontro configurada.");
        }

        var duracoes = WorkloadCalculator.CalcularDuracaoEncontros(disciplina.CargaHoraria, duracao);
        var feriados = await _query.ObterFeriadosAsync(programacao.DataInicial, programacao.DataFinal, ct);
        var diasSelecionados = programacao.DiasSemana.ToHashSet();
        var bloqueados = BloquearDatas(feriados);

        var encontros = new List<PreviaEncontroItem>();
        var ocorrencias = new List<IntervaloTempo>();
        var avisos = new List<string>();
        var erros = new List<string>();

        var indice = 0;
        for (var data = programacao.DataInicial; data <= programacao.DataFinal && indice < duracoes.Count; data = data.AddDays(1))
        {
            var dia = DiaSemanaHelper.De(data);
            if (!diasSelecionados.Contains(dia) || bloqueados.Contains(data))
            {
                continue;
            }

            var horaInicio = programacao.HoraInicio;
            var horaFim = horaInicio.AddMinutes(duracoes[indice]);

            encontros.Add(new PreviaEncontroItem(disciplina.Id, data, horaInicio, horaFim, duracoes[indice]));
            ocorrencias.Add(IntervaloTempo.De(data, horaInicio, horaFim));
            indice++;
        }

        var completa = indice == duracoes.Count;
        if (!completa)
        {
            avisos.Add("O período informado não é suficiente para completar a carga horária da disciplina.");
        }

        if (programacao.InstrutorId.HasValue)
        {
            erros.AddRange(await _conflito.ValidarInstrutorAsync(
                programacao.InstrutorId.Value, disciplina.Id, ocorrencias, ct));
        }

        if (programacao.AmbienteId.HasValue)
        {
            erros.AddRange(await _conflito.ValidarAmbienteAsync(
                programacao.AmbienteId.Value, programacao.TurmaId, ocorrencias, ct));
        }

        return new PreviaGeracaoResponse(completa, encontros, avisos, erros);
    }

    private static HashSet<DateOnly> BloquearDatas(IReadOnlyList<FeriadoRecesso> feriados)
    {
        var bloqueados = new HashSet<DateOnly>();
        foreach (var feriado in feriados)
        {
            var fim = feriado.DataFim ?? feriado.DataInicio;
            for (var data = feriado.DataInicio; data <= fim; data = data.AddDays(1))
            {
                bloqueados.Add(data);
            }
        }

        return bloqueados;
    }
}
