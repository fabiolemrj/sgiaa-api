using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Calendario;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

/// <summary>Gera a prévia de encontros de uma programação, confirma a geração e simula recálculos.</summary>
public class CalendarGenerationService : ICalendarGenerationService
{
    private readonly IRepository<Programacao> _programacoes;
    private readonly IRepository<Encontro> _encontros;
    private readonly ICalendarioQueryRepository _query;
    private readonly ScheduleConflictValidator _conflito;

    public CalendarGenerationService(
        IRepository<Programacao> programacoes,
        IRepository<Encontro> encontros,
        ICalendarioQueryRepository query,
        ScheduleConflictValidator conflito)
    {
        _programacoes = programacoes;
        _encontros = encontros;
        _query = query;
        _conflito = conflito;
    }

    public async Task<PreviaGeracaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default)
    {
        var programacao = await ObterProgramacaoAsync(programacaoId, ct);
        var resultado = await GerarAsync(programacao, ct);

        return new PreviaGeracaoResponse(resultado.Completa, resultado.Itens, resultado.Avisos, resultado.Erros);
    }

    public async Task<ConfirmacaoGeracaoResponse> ConfirmarGeracaoAsync(int programacaoId, CancellationToken ct = default)
    {
        var programacao = await ObterProgramacaoAsync(programacaoId, ct);

        var existentes = await _encontros.ListarAsync(e => e.ProgramacaoId == programacaoId, ct);
        if (existentes.Count > 0)
        {
            throw new ConflitoException(
                "Esta programação já possui encontros gerados. Use o recálculo ou a reorganização para alterar a agenda.");
        }

        var resultado = await GerarAsync(programacao, ct);

        if (resultado.Erros.Count > 0)
        {
            throw new ConflitoException("A geração não pode ser confirmada com conflitos: " + string.Join(" ", resultado.Erros));
        }

        if (!resultado.Completa)
        {
            throw new ConflitoException("A geração não pode ser confirmada: o período é insuficiente para a carga horária.");
        }

        if (resultado.Itens.Count == 0)
        {
            throw new ConflitoException("Nenhum encontro foi gerado para confirmação.");
        }

        var encontros = resultado.Itens
            .Select(item => new Encontro(
                programacao.Id,
                item.Data,
                item.HoraInicio,
                item.HoraFim,
                item.DuracaoMinutos,
                programacao.InstrutorId,
                programacao.AmbienteId))
            .ToList();

        await _encontros.AdicionarVariosAsync(encontros, ct);

        return new ConfirmacaoGeracaoResponse(programacao.Id, encontros.Count, encontros.Select(e => e.Id).ToList());
    }

    public async Task<PreviaRecalculoResponse> RecalcularPreviaAsync(int programacaoId, CancellationToken ct = default)
    {
        var programacao = await ObterProgramacaoAsync(programacaoId, ct);
        var disciplina = await _query.ObterDisciplinaAsync(programacao.DisciplinaId, ct)
            ?? throw new NaoEncontradoException("Disciplina");

        var duracao = WorkloadCalculator.ResolverDuracaoAplicavel(
            disciplina.DuracaoPadraoMinutos,
            disciplina.DuracaoEspecificaMinutos);

        if (duracao <= 0)
        {
            throw new ConflitoException("A disciplina não possui duração de encontro configurada.");
        }

        var existentes = await _encontros.ListarAsync(e => e.ProgramacaoId == programacaoId, ct);
        var realizados = existentes.Where(e => e.Situacao == SituacaoEncontro.Realizada).ToList();
        var futurosExistentes = existentes.Where(e => e.Situacao != SituacaoEncontro.Realizada).ToList();

        var cargaRealizadaMinutos = realizados.Sum(e => e.DuracaoMinutos);
        var cargaTotalMinutos = disciplina.CargaHoraria * 60;
        var cargaRestanteMinutos = cargaTotalMinutos - cargaRealizadaMinutos;

        var avisos = new List<string>();
        var erros = new List<string>();

        if (cargaRestanteMinutos <= 0)
        {
            avisos.Add("A carga horária da disciplina já foi cumprida pelos encontros realizados.");
            return new PreviaRecalculoResponse(true, [], realizados.Count, futurosExistentes.Count, avisos, erros);
        }

        var duracoes = WorkloadCalculator.CalcularDuracaoEncontrosPorMinutos(cargaRestanteMinutos, duracao);
        var feriados = await _query.ObterFeriadosAsync(programacao.DataInicial, programacao.DataFinal, ct);
        var diasSelecionados = programacao.DiasSemana.ToHashSet();
        var bloqueados = BloquearDatas(feriados);
        var dataInicio = realizados.Count > 0 ? realizados.Max(e => e.Data).AddDays(1) : programacao.DataInicial;

        var itens = new List<PreviaEncontroItem>();
        var ocorrencias = new List<IntervaloTempo>();

        var indice = 0;
        for (var data = dataInicio; data <= programacao.DataFinal && indice < duracoes.Count; data = data.AddDays(1))
        {
            var dia = DiaSemanaHelper.De(data);
            if (!diasSelecionados.Contains(dia) || bloqueados.Contains(data))
            {
                continue;
            }

            var horaInicio = programacao.HoraInicio;
            var horaFim = horaInicio.AddMinutes(duracoes[indice]);

            itens.Add(new PreviaEncontroItem(disciplina.Id, data, horaInicio, horaFim, duracoes[indice]));
            ocorrencias.Add(IntervaloTempo.De(data, horaInicio, horaFim));
            indice++;
        }

        var completa = indice == duracoes.Count;
        if (!completa)
        {
            avisos.Add("O período informado não é suficiente para completar a carga horária restante.");
        }

        if (programacao.InstrutorId.HasValue)
        {
            erros.AddRange(await _conflito.ValidarInstrutorAsync(
                programacao.InstrutorId.Value, disciplina.Id, ocorrencias, programacaoId, ct));
        }

        if (programacao.AmbienteId.HasValue)
        {
            erros.AddRange(await _conflito.ValidarAmbienteAsync(
                programacao.AmbienteId.Value, programacao.TurmaId, ocorrencias, programacaoId, ct));
        }

        return new PreviaRecalculoResponse(completa, itens, realizados.Count, futurosExistentes.Count, avisos, erros);
    }

    private async Task<Programacao> ObterProgramacaoAsync(int programacaoId, CancellationToken ct)
        => await _programacoes.ObterPorIdAsync(programacaoId, ct)
            ?? throw new NaoEncontradoException("Programação");

    private async Task<ResultadoGeracao> GerarAsync(Programacao programacao, CancellationToken ct)
    {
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

        var itens = new List<PreviaEncontroItem>();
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

            itens.Add(new PreviaEncontroItem(disciplina.Id, data, horaInicio, horaFim, duracoes[indice]));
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
                programacao.InstrutorId.Value, disciplina.Id, ocorrencias, ct: ct));
        }

        if (programacao.AmbienteId.HasValue)
        {
            erros.AddRange(await _conflito.ValidarAmbienteAsync(
                programacao.AmbienteId.Value, programacao.TurmaId, ocorrencias, ct: ct));
        }

        return new ResultadoGeracao(completa, itens, avisos, erros);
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

    private sealed record ResultadoGeracao(
        bool Completa,
        List<PreviaEncontroItem> Itens,
        List<string> Avisos,
        List<string> Erros);
}
