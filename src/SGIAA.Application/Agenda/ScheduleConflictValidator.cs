using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

/// <summary>Validação centralizada de conflitos de instrutor e ambiente.</summary>
public class ScheduleConflictValidator
{
    private readonly ICalendarioQueryRepository _query;

    public ScheduleConflictValidator(ICalendarioQueryRepository query) => _query = query;

    /// <summary>Garante que o instrutor existe, está ativo e possui aptidão Apto para a disciplina.</summary>
    public async Task ValidarAlocacaoInstrutorAsync(
        int instrutorId,
        int disciplinaId,
        CancellationToken ct = default)
    {
        var erros = await ValidarInstrutorAsync(instrutorId, disciplinaId, [], ct: ct);
        if (erros.Count > 0)
        {
            throw new ValidacaoException(string.Join(" ", erros));
        }
    }

    public async Task<IReadOnlyList<string>> ValidarInstrutorAsync(
        int instrutorId,
        int disciplinaId,
        IReadOnlyList<IntervaloTempo> ocorrencias,
        int? programacaoIdParaIgnorar = null,
        IReadOnlyCollection<int>? programacoesIgnoradas = null,
        CancellationToken ct = default)
    {
        var erros = new List<string>();

        var instrutor = await _query.ObterInstrutorAsync(instrutorId, ct);
        if (instrutor is null)
        {
            erros.Add("Instrutor não encontrado.");
            return erros;
        }

        if (instrutor.Situacao != StatusAtivo.Ativo)
        {
            erros.Add($"O instrutor {instrutor.NomeCompleto} está inativo.");
            return erros;
        }

        var aptidao = await _query.ObterAptidaoAsync(instrutorId, disciplinaId, ct);
        if (aptidao != StatusAptidao.Apto)
        {
            erros.Add("O instrutor não está apto para a disciplina.");
        }

        var disponibilidades = await _query.ObterDisponibilidadesAsync(instrutorId, ct);
        foreach (var ocorrencia in ocorrencias)
        {
            var dia = DiaSemanaHelper.De(DateOnly.FromDateTime(ocorrencia.Inicio));
            var disponivel = disponibilidades.Any(d =>
                d.DiaSemana == dia
                && ocorrencia.Inicio.TimeOfDay >= d.HoraInicio.ToTimeSpan()
                && ocorrencia.Fim.TimeOfDay <= d.HoraFim.ToTimeSpan());

            if (!disponivel)
            {
                erros.Add($"Instrutor indisponível em {ocorrencia.Inicio:dd/MM/yyyy HH:mm}.");
            }
        }

        if (ocorrencias.Count > 0)
        {
            var dataInicio = DateOnly.FromDateTime(ocorrencias.Min(o => o.Inicio));
            var dataFim = DateOnly.FromDateTime(ocorrencias.Max(o => o.Inicio));
            var existentes = await _query.ObterEncontrosInstrutorAsync(instrutorId, dataInicio, dataFim, ct);
            existentes = FiltrarIgnoradas(existentes, programacaoIdParaIgnorar, programacoesIgnoradas);

            erros.AddRange(DetectarSobreposicao(existentes, ocorrencias, "Conflito de horário do instrutor"));
        }

        return erros;
    }

    public async Task<IReadOnlyList<string>> ValidarAmbienteAsync(
        int ambienteId,
        int turmaId,
        IReadOnlyList<IntervaloTempo> ocorrencias,
        int? programacaoIdParaIgnorar = null,
        IReadOnlyCollection<int>? programacoesIgnoradas = null,
        CancellationToken ct = default)
    {
        var erros = new List<string>();

        var ambiente = await _query.ObterAmbienteAsync(ambienteId, ct);
        if (ambiente is null)
        {
            erros.Add("Ambiente não encontrado.");
            return erros;
        }

        if (ambiente.Situacao != StatusAtivo.Ativo)
        {
            erros.Add($"O ambiente {ambiente.Nome} está inativo.");
            return erros;
        }

        var turma = await _query.ObterTurmaAsync(turmaId, ct);
        if (turma is not null && turma.QuantidadeAlunos > ambiente.CapacidadeMaxima)
        {
            erros.Add($"Ambiente sem capacidade: {turma.QuantidadeAlunos} alunos excedem {ambiente.CapacidadeMaxima} lugares.");
        }

        if (ocorrencias.Count > 0)
        {
            var dataInicio = DateOnly.FromDateTime(ocorrencias.Min(o => o.Inicio));
            var dataFim = DateOnly.FromDateTime(ocorrencias.Max(o => o.Inicio));
            var existentes = await _query.ObterEncontrosAmbienteAsync(ambienteId, dataInicio, dataFim, ct);
            existentes = FiltrarIgnoradas(existentes, programacaoIdParaIgnorar, programacoesIgnoradas);

            erros.AddRange(DetectarSobreposicao(existentes, ocorrencias, "Conflito de ocupação do ambiente"));
        }

        return erros;
    }

    private static IReadOnlyList<Encontro> FiltrarIgnoradas(
        IReadOnlyList<Encontro> existentes,
        int? programacaoIdParaIgnorar,
        IReadOnlyCollection<int>? programacoesIgnoradas)
        => existentes
            .Where(e => e.ProgramacaoId != programacaoIdParaIgnorar)
            .Where(e => programacoesIgnoradas is null || !programacoesIgnoradas.Contains(e.ProgramacaoId))
            .ToList();

    private static IEnumerable<string> DetectarSobreposicao(
        IReadOnlyList<Encontro> existentes,
        IReadOnlyList<IntervaloTempo> ocorrencias,
        string prefixo)
    {
        foreach (var existente in existentes)
        {
            var intervalo = IntervaloTempo.De(existente.Data, existente.HoraInicio, existente.HoraFim);
            if (ocorrencias.Any(o => o.Sobrepoe(intervalo)))
            {
                yield return $"{prefixo} em {existente.Data:dd/MM/yyyy} {existente.HoraInicio:HH\\:mm}.";
            }
        }
    }
}
