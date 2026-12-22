using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

/// <summary>
/// Reorganização do calendário: recalcula a programação informada e todas as disciplinas
/// subsequentes da mesma turma (ordem da sequência curricular) em uma única transação.
/// </summary>
public class CalendarReorganizationService : ICalendarReorganizationService
{
    private const string EndpointConfirmar = "agenda/reorganizacoes/confirmar";

    private readonly ICalendarGenerationService _geracao;
    private readonly IRepository<Programacao> _programacoes;
    private readonly ICalendarioQueryRepository _query;
    private readonly IReorganizacaoRepository _reorganizacao;
    private readonly IAuditoriaService _auditoria;
    private readonly IUnitOfWork _uow;
    private readonly IIdempotenciaRepository _idempotencia;
    private readonly IUsuarioContextoService _usuarioContexto;

    public CalendarReorganizationService(
        ICalendarGenerationService geracao,
        IRepository<Programacao> programacoes,
        ICalendarioQueryRepository query,
        IReorganizacaoRepository reorganizacao,
        IAuditoriaService auditoria,
        IUnitOfWork uow,
        IIdempotenciaRepository idempotencia,
        IUsuarioContextoService usuarioContexto)
    {
        _geracao = geracao;
        _programacoes = programacoes;
        _query = query;
        _reorganizacao = reorganizacao;
        _auditoria = auditoria;
        _uow = uow;
        _idempotencia = idempotencia;
        _usuarioContexto = usuarioContexto;
    }

    public async Task<PreviaReorganizacaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default)
    {
        var planos = await PlanejarAsync(programacaoId, reporCargaCancelada: false, ct);

        var programacoes = planos
            .Select(plano => new PreviaReorganizacaoProgramacao(
                plano.Programacao.Id,
                plano.Programacao.DisciplinaId,
                plano.Previa.Completa,
                plano.EncontrosAtuais.Select(EncontroResponse.De).ToList(),
                plano.Previa.EncontrosFuturos,
                plano.Previa.EncontrosRealizadosPreservados,
                plano.Previa.EncontrosCanceladosPreservados,
                plano.Previa.NovaDataInicial ?? plano.Programacao.DataInicial,
                plano.Previa.NovaDataFinal ?? plano.Programacao.DataFinal,
                plano.Previa.Avisos,
                plano.Previa.Erros,
                plano.Previa.EncontrosFixadosPreservados))
            .ToList();

        var erros = programacoes.SelectMany(p => p.Erros).Distinct().ToList();
        var completa = erros.Count == 0 && programacoes.All(p => p.Completa);

        return new PreviaReorganizacaoResponse(completa, programacoes, erros);
    }

    public async Task<ConfirmacaoReorganizacaoResponse> ConfirmarAsync(
        int programacaoId,
        string? chaveIdempotencia = null,
        CancellationToken ct = default)
        => await _uow.ExecutarEmTransacaoAsync(async () =>
        {
            if (!string.IsNullOrWhiteSpace(chaveIdempotencia)
                && !await _idempotencia.RegistrarAsync(chaveIdempotencia, EndpointConfirmar, ct))
            {
                throw new ConflitoException("Requisição já processada para esta chave de idempotência.");
            }

            var resultado = await ReorganizarCadeiaAsync(programacaoId, reporCargaCancelada: false, ct);
            return new ConfirmacaoReorganizacaoResponse(programacaoId, resultado.Programacoes);
        }, ct);

    public Task<ResultadoReorganizacaoCadeia> ReorganizarCadeiaAsync(
        int programacaoId,
        bool reporCargaCancelada,
        CancellationToken ct = default)
        => _uow.ExecutarEmTransacaoAsync(async () =>
        {
            var planos = await PlanejarAsync(programacaoId, reporCargaCancelada, ct);

            var erros = planos.SelectMany(p => p.Previa.Erros).Distinct().ToList();
            if (erros.Count > 0)
            {
                throw new ConflitoException("A reorganização não pode ser confirmada: " + string.Join(" ", erros));
            }

            if (planos.Any(p => !p.Previa.Completa))
            {
                throw new ConflitoException("A reorganização não pode ser confirmada: período insuficiente para a carga horária.");
            }

            var resultados = new List<ReorganizacaoProgramacaoResultado>();

            foreach (var plano in planos)
            {
                if (!plano.PossuiAlteracao)
                {
                    continue;
                }

                var programacao = plano.Programacao;
                var novos = plano.Previa.EncontrosFuturos
                    .Select(item => new Encontro(
                        programacao.Id,
                        item.Data,
                        item.HoraInicio,
                        item.HoraFim,
                        item.DuracaoMinutos,
                        programacao.InstrutorId,
                        programacao.AmbienteId))
                    .ToList();

                var substituicao = await _reorganizacao.SubstituirFuturosAsync(
                    programacao.Id, novos, _usuarioContexto.UsuarioId, ct);

                programacao.AjustarPeriodo(
                    plano.Previa.NovaDataInicial ?? programacao.DataInicial,
                    plano.Previa.NovaDataFinal ?? programacao.DataFinal);
                programacao.MarcarReorganizada();
                await _programacoes.SalvarAsync(ct);

                var reorganizados = substituicao.Atualizados + substituicao.Removidos;
                await _auditoria.RegistrarAsync(new AuditoriaEvento(
                    "Agenda",
                    "Reorganizar",
                    OrigemOperacao.Web,
                    usuarioId: _usuarioContexto.UsuarioId,
                    entidade: "Programacao",
                    registroId: programacao.Id.ToString(),
                    valoresNovos: $"encontrosReorganizados={reorganizados}; encontrosCriados={substituicao.Criados}; encontrosCanceladosPreservados={substituicao.CanceladosPreservados}; encontrosFixadosPreservados={plano.Previa.EncontrosFixadosPreservados}; periodo={programacao.DataInicial:yyyy-MM-dd} a {programacao.DataFinal:yyyy-MM-dd}",
                    resultado: "Sucesso"), ct);

                resultados.Add(new ReorganizacaoProgramacaoResultado(
                    programacao.Id,
                    programacao.DisciplinaId,
                    reorganizados,
                    substituicao.Criados,
                    substituicao.CanceladosPreservados,
                    programacao.DataInicial,
                    programacao.DataFinal,
                    plano.Previa.EncontrosFixadosPreservados));
            }

            return new ResultadoReorganizacaoCadeia(resultados);
        }, ct);

    private async Task<List<PlanoReorganizacao>> PlanejarAsync(
        int programacaoId,
        bool reporCargaCancelada,
        CancellationToken ct)
    {
        var origem = await _programacoes.ObterPorIdAsync(programacaoId, ct)
            ?? throw new NaoEncontradoException("Programação");

        var cadeia = await ObterCadeiaAsync(origem, ct);
        var ignoradas = cadeia.Select(p => p.Id).ToHashSet();

        var planos = new List<PlanoReorganizacao>();
        DateOnly? dataInicioMinima = null;

        foreach (var programacao in cadeia)
        {
            var opcoes = new OpcoesRecalculo(
                dataInicioMinima,
                ignoradas,
                programacao.Id == origem.Id && reporCargaCancelada,
                PermitirEstenderPeriodo: true);

            var previa = await _geracao.RecalcularPreviaAsync(programacao.Id, opcoes, ct);
            var existentes = previa.EncontrosRealizadosPreservados
                + previa.EncontrosFuturosSubstituidos
                + previa.EncontrosCanceladosPreservados
                + previa.EncontrosFixadosPreservados;

            if (existentes == 0)
            {
                // Disciplina seguinte sem agenda gerada: não é reorganizada nem interrompe a cadeia.
                continue;
            }

            var atuais = await _reorganizacao.ObterFuturosAsync(programacao.Id, ct);
            planos.Add(new PlanoReorganizacao(programacao, previa, atuais));

            dataInicioMinima = (previa.UltimaDataOcupada ?? programacao.DataFinal).AddDays(1);
        }

        return planos;
    }

    private async Task<List<Programacao>> ObterCadeiaAsync(Programacao origem, CancellationToken ct)
    {
        var todas = await _programacoes.ListarAsync(
            p => p.TurmaId == origem.TurmaId && p.CursoId == origem.CursoId, ct);

        var sequencias = await _query.ObterSequenciasPorCursoAsync(origem.CursoId, ct);
        var ordemPorDisciplina = sequencias
            .GroupBy(s => s.DisciplinaId)
            .ToDictionary(g => g.Key, g => g.Min(s => s.Ordem));

        int Ordem(Programacao p) => ordemPorDisciplina.TryGetValue(p.DisciplinaId, out var ordem) ? ordem : int.MaxValue;

        var ordenadas = todas
            .Where(p => p.Id != origem.Id)
            .Append(origem)
            .OrderBy(Ordem)
            .ThenBy(p => p.DataInicial)
            .ThenBy(p => p.Id)
            .ToList();

        var posicao = ordenadas.FindIndex(p => p.Id == origem.Id);
        var cadeia = new List<Programacao> { origem };

        foreach (var subsequente in ordenadas.Skip(posicao + 1))
        {
            var rastreada = await _programacoes.ObterPorIdAsync(subsequente.Id, ct);
            if (rastreada is not null)
            {
                cadeia.Add(rastreada);
            }
        }

        return cadeia;
    }

    private sealed record PlanoReorganizacao(
        Programacao Programacao,
        PreviaRecalculoResponse Previa,
        IReadOnlyList<Encontro> EncontrosAtuais)
    {
        public bool PossuiAlteracao => Previa.EncontrosFuturosSubstituidos > 0 || Previa.EncontrosFuturos.Count > 0;
    }
}
