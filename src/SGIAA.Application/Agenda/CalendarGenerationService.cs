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

    public Task<PreviaRecalculoResponse> RecalcularPreviaAsync(int programacaoId, CancellationToken ct = default)
        => RecalcularPreviaAsync(programacaoId, new OpcoesRecalculo(), ct);

    public async Task<PreviaRecalculoResponse> RecalcularPreviaAsync(
        int programacaoId,
        OpcoesRecalculo opcoes,
        CancellationToken ct = default)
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
        var cancelados = existentes.Where(e => e.Situacao == SituacaoEncontro.Cancelada).ToList();
        var fixados = existentes
            .Where(e => e.Situacao != SituacaoEncontro.Realizada
                        && e.Situacao != SituacaoEncontro.Cancelada
                        && e.Fixo)
            .ToList();
        var planejaveis = existentes
            .Where(e => e.Situacao != SituacaoEncontro.Realizada
                        && e.Situacao != SituacaoEncontro.Cancelada
                        && !e.Fixo)
            .ToList();

        var avisos = new List<string>();
        var erros = new List<string>();

        var cargaHorariaTotalMinutos = disciplina.CargaHoraria * 60;
        var cargaRealizadaMinutos = realizados.Sum(e => e.DuracaoMinutos);
        var cargaCanceladaMinutos = cancelados.Sum(e => e.DuracaoMinutos);
        var cargaFixadaMinutos = fixados.Sum(e => e.DuracaoMinutos);
        var cargaAlvoMinutos = cargaHorariaTotalMinutos - cargaRealizadaMinutos
            - (opcoes.ReporCargaCancelada ? 0 : cargaCanceladaMinutos)
            - cargaFixadaMinutos;

        var ultimaRealizada = realizados.Count > 0 ? realizados.Max(e => e.Data) : (DateOnly?)null;

        if (opcoes.DataInicioMinima is { } inicioMinimoCadeia)
        {
            erros.AddRange(ValidarFixadosNaCadeia(fixados, inicioMinimoCadeia));
        }

        erros.AddRange(ValidarSobreposicaoAncoras(fixados, realizados));

        if (cargaAlvoMinutos <= 0)
        {
            avisos.Add("A carga horária da disciplina já foi cumprida pelos encontros realizados, fixados e cancelados.");
            var primeiraCumprida = PrimeiraData(
                realizados.Select(e => e.Data), fixados.Select(e => e.Data));
            var ultimaCumprida = UltimaData(
                realizados.Select(e => e.Data), fixados.Select(e => e.Data));

            return new PreviaRecalculoResponse(
                true, [], realizados.Count, planejaveis.Count, avisos, erros,
                cancelados.Count,
                primeiraCumprida.HasValue && primeiraCumprida.Value < programacao.DataInicial
                    ? primeiraCumprida.Value
                    : programacao.DataInicial,
                ultimaCumprida.HasValue && ultimaCumprida.Value > programacao.DataFinal
                    ? ultimaCumprida.Value
                    : programacao.DataFinal,
                ultimaCumprida,
                fixados.Count);
        }

        if (programacao.DiasSemana.Count == 0)
        {
            erros.Add("A programação não possui dias da semana configurados.");
            return new PreviaRecalculoResponse(
                false, [], realizados.Count, planejaveis.Count, avisos, erros,
                cancelados.Count, programacao.DataInicial, programacao.DataFinal, ultimaRealizada, fixados.Count);
        }

        var duracoes = WorkloadCalculator.CalcularDuracaoEncontrosPorMinutos(cargaAlvoMinutos, duracao);

        var dataInicio = opcoes.DataInicioMinima ?? programacao.DataInicial;
        if (ultimaRealizada.HasValue)
        {
            var aposRealizada = ultimaRealizada.Value.AddDays(1);
            if (aposRealizada > dataInicio)
            {
                dataInicio = aposRealizada;
            }
        }

        var limiteBusca = opcoes.PermitirEstenderPeriodo
            ? (programacao.DataFinal > dataInicio ? programacao.DataFinal : dataInicio).AddYears(5)
            : programacao.DataFinal;

        var feriados = await _query.ObterFeriadosAsync(dataInicio, limiteBusca, ct);
        var bloqueados = BloquearDatas(feriados);
        foreach (var cancelado in cancelados)
        {
            // Datas de encontros cancelados permanecem ocupadas pelo registro do cancelamento.
            bloqueados.Add(cancelado.Data);
        }

        foreach (var fixado in fixados)
        {
            // Datas de encontros fixados manualmente não são reutilizadas pelo recálculo.
            bloqueados.Add(fixado.Data);
        }

        var diasSelecionados = programacao.DiasSemana.ToHashSet();
        var itens = new List<PreviaEncontroItem>();
        var ocorrencias = new List<IntervaloTempo>();

        var indice = 0;
        for (var data = dataInicio; data <= limiteBusca && indice < duracoes.Count; data = data.AddDays(1))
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
                programacao.InstrutorId.Value,
                disciplina.Id,
                ocorrencias,
                programacaoId,
                opcoes.ProgramacoesIgnoradas,
                ct));
        }

        if (programacao.AmbienteId.HasValue)
        {
            erros.AddRange(await _conflito.ValidarAmbienteAsync(
                programacao.AmbienteId.Value,
                programacao.TurmaId,
                ocorrencias,
                programacaoId,
                opcoes.ProgramacoesIgnoradas,
                ct));
        }

        var datasFixadas = fixados.Select(e => e.Data).ToList();
        var datasRealizadas = realizados.Select(e => e.Data).ToList();
        var datasGeradas = itens.Select(i => i.Data).ToList();

        var primeiraOcupada = PrimeiraData(datasGeradas, datasFixadas, datasRealizadas);
        erros.AddRange(await ValidarSequenciaAsync(programacao, primeiraOcupada, opcoes.ProgramacoesIgnoradas, ct));

        var ultimaOcupada = UltimaData(datasGeradas, datasFixadas, datasRealizadas);
        var novaDataInicial = primeiraOcupada.HasValue && primeiraOcupada.Value < programacao.DataInicial
            ? primeiraOcupada.Value
            : programacao.DataInicial;
        var novaDataFinal = ultimaOcupada.HasValue && ultimaOcupada.Value > programacao.DataFinal
            ? ultimaOcupada.Value
            : programacao.DataFinal;

        return new PreviaRecalculoResponse(
            completa, itens, realizados.Count, planejaveis.Count, avisos, erros,
            cancelados.Count, novaDataInicial, novaDataFinal, ultimaOcupada, fixados.Count);
    }

    private static DateOnly? PrimeiraData(params IEnumerable<DateOnly>[] listas)
    {
        var todas = listas.SelectMany(l => l).ToList();
        return todas.Count > 0 ? todas.Min() : null;
    }

    private static DateOnly? UltimaData(params IEnumerable<DateOnly>[] listas)
    {
        var todas = listas.SelectMany(l => l).ToList();
        return todas.Count > 0 ? todas.Max() : null;
    }

    private static List<string> ValidarFixadosNaCadeia(IReadOnlyList<Encontro> fixados, DateOnly dataInicioMinima)
    {
        var erros = new List<string>();
        var limiteAnterior = dataInicioMinima.AddDays(-1);

        foreach (var fixado in fixados.Where(f => f.Data < dataInicioMinima).OrderBy(f => f.Data))
        {
            erros.Add(
                $"Encontro fixado em {fixado.Data:dd/MM/yyyy} ocorre antes do término previsto da disciplina anterior ({limiteAnterior:dd/MM/yyyy}).");
        }

        return erros;
    }

    private static List<string> ValidarSobreposicaoAncoras(
        IReadOnlyList<Encontro> fixados,
        IReadOnlyList<Encontro> realizados)
    {
        var erros = new List<string>();
        var ancoras = fixados.Concat(realizados).OrderBy(e => e.Data).ThenBy(e => e.HoraInicio).ToList();

        for (var i = 0; i < ancoras.Count; i++)
        {
            for (var j = i + 1; j < ancoras.Count; j++)
            {
                var primeiro = IntervaloTempo.De(ancoras[i].Data, ancoras[i].HoraInicio, ancoras[i].HoraFim);
                var segundo = IntervaloTempo.De(ancoras[j].Data, ancoras[j].HoraInicio, ancoras[j].HoraFim);
                if (primeiro.Sobrepoe(segundo))
                {
                    erros.Add(
                        $"Encontro fixado em {ancoras[j].Data:dd/MM/yyyy} {ancoras[j].HoraInicio:HH\\:mm} se sobrepõe a outro encontro da mesma programação.");
                }
            }
        }

        return erros;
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

        erros.AddRange(await ValidarSequenciaAsync(
            programacao,
            itens.Count > 0 ? itens[0].Data : (DateOnly?)null,
            programacoesIgnoradas: null,
            ct));

        return new ResultadoGeracao(completa, itens, avisos, erros);
    }

    /// <summary>
    /// Garante que a disciplina não inicie antes do término previsto das disciplinas anteriores
    /// da cadeia curricular do curso na mesma turma.
    /// </summary>
    private async Task<List<string>> ValidarSequenciaAsync(
        Programacao programacao,
        DateOnly? primeiraData,
        IReadOnlyCollection<int>? programacoesIgnoradas,
        CancellationToken ct)
    {
        var erros = new List<string>();
        if (primeiraData is null)
        {
            return erros;
        }

        var sequencias = await _query.ObterSequenciasPorCursoAsync(programacao.CursoId, ct);
        var ordemAtual = sequencias
            .Where(s => s.DisciplinaId == programacao.DisciplinaId)
            .Select(s => (int?)s.Ordem)
            .Min();
        if (ordemAtual is null)
        {
            return erros;
        }

        var anteriores = sequencias
            .Where(s => s.Ordem < ordemAtual.Value)
            .ToDictionary(s => s.DisciplinaId, s => s.Ordem);
        if (anteriores.Count == 0)
        {
            return erros;
        }

        var programacoesTurma = await _programacoes.ListarAsync(
            p => p.TurmaId == programacao.TurmaId && p.Id != programacao.Id, ct);

        foreach (var anterior in programacoesTurma.Where(p =>
                     anteriores.ContainsKey(p.DisciplinaId)
                     && (programacoesIgnoradas is null || !programacoesIgnoradas.Contains(p.Id))))
        {
            var encontros = await _encontros.ListarAsync(e => e.ProgramacaoId == anterior.Id, ct);
            var ultima = encontros
                .Where(e => e.Situacao != SituacaoEncontro.Cancelada)
                .Select(e => (DateOnly?)e.Data)
                .Max();

            if (ultima.HasValue && primeiraData.Value <= ultima.Value)
            {
                erros.Add(
                    $"A disciplina {programacao.DisciplinaId} (ordem {ordemAtual.Value}) deve iniciar após o término previsto da disciplina {anterior.DisciplinaId} (ordem {anteriores[anterior.DisciplinaId]}) em {ultima.Value:dd/MM/yyyy}.");
            }
        }

        return erros;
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
