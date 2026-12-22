using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

public class EncontroService : IEncontroService
{
    private const string EndpointSituacao = "encontros/situacao";
    private const string EndpointRemanejar = "encontros/remanejar";

    private readonly IRepository<Encontro> _encontros;
    private readonly IRepository<EncontroHistorico> _historicos;
    private readonly IRepository<Programacao> _programacoes;
    private readonly IUsuarioContextoService _usuarioContexto;
    private readonly ScheduleConflictValidator _conflito;
    private readonly IUnitOfWork _uow;
    private readonly IIdempotenciaRepository _idempotencia;
    private readonly ICalendarReorganizationService _reorganizacao;

    public EncontroService(
        IRepository<Encontro> encontros,
        IRepository<EncontroHistorico> historicos,
        IRepository<Programacao> programacoes,
        IUsuarioContextoService usuarioContexto,
        ScheduleConflictValidator conflito,
        IUnitOfWork uow,
        IIdempotenciaRepository idempotencia,
        ICalendarReorganizationService reorganizacao)
    {
        _encontros = encontros;
        _historicos = historicos;
        _programacoes = programacoes;
        _usuarioContexto = usuarioContexto;
        _conflito = conflito;
        _uow = uow;
        _idempotencia = idempotencia;
        _reorganizacao = reorganizacao;
    }

    public async Task<IReadOnlyList<EncontroResponse>> ListarAsync(int? programacaoId = null, CancellationToken ct = default)
    {
        var encontros = programacaoId is null
            ? await _encontros.ListarAsync(ct)
            : await _encontros.ListarAsync(e => e.ProgramacaoId == programacaoId, ct);

        return encontros
            .OrderBy(e => e.Data).ThenBy(e => e.HoraInicio)
            .Select(EncontroResponse.De).ToList();
    }

    public async Task<EncontroResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var encontro = await _encontros.ObterPorIdAsync(id, ct);
        return encontro is null ? null : EncontroResponse.De(encontro);
    }

    public async Task<EncontroResponse> CriarAsync(CriarEncontroRequest request, CancellationToken ct = default)
    {
        var programacao = await _programacoes.ObterPorIdAsync(request.ProgramacaoId, ct)
            ?? throw new NaoEncontradoException("Programação");

        if (request.InstrutorId is { } instrutorId)
        {
            await _conflito.ValidarAlocacaoInstrutorAsync(instrutorId, programacao.DisciplinaId, ct);
        }

        var encontro = new Encontro(
            request.ProgramacaoId,
            request.Data,
            request.HoraInicio,
            request.HoraFim,
            request.DuracaoMinutos,
            request.InstrutorId,
            request.AmbienteId);

        await _encontros.AdicionarAsync(encontro, ct);
        return EncontroResponse.De(encontro);
    }

    public async Task RemanejarAsync(
        int id,
        AtualizarEncontroRequest request,
        string? chaveIdempotencia = null,
        CancellationToken ct = default)
    {
        var encontro = await _encontros.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Encontro");

        if (request.InstrutorId is { } instrutorId && instrutorId != encontro.InstrutorId)
        {
            var programacao = await _programacoes.ObterPorIdAsync(encontro.ProgramacaoId, ct)
                ?? throw new NaoEncontradoException("Programação");
            await _conflito.ValidarAlocacaoInstrutorAsync(instrutorId, programacao.DisciplinaId, ct);
        }

        var mudouHorario = encontro.Data != request.Data
            || encontro.HoraInicio != request.HoraInicio
            || encontro.HoraFim != request.HoraFim;

        if (!mudouHorario)
        {
            encontro.TrocarInstrutor(request.InstrutorId);
            encontro.TrocarAmbiente(request.AmbienteId);
            encontro.RegistrarHistorico("Encontro remanejado (data/horário/recursos).", OrigemOperacao.Web, _usuarioContexto.UsuarioId);
            await _encontros.SalvarAsync(ct);
            return;
        }

        await _uow.ExecutarEmTransacaoAsync(async () =>
        {
            if (!string.IsNullOrWhiteSpace(chaveIdempotencia)
                && !await _idempotencia.RegistrarAsync(chaveIdempotencia, EndpointRemanejar, ct))
            {
                throw new ConflitoException("Requisição já processada para esta chave de idempotência.");
            }

            encontro.Remanejar(request.Data, request.HoraInicio, request.HoraFim);
            encontro.TrocarInstrutor(request.InstrutorId);
            encontro.TrocarAmbiente(request.AmbienteId);
            // O encontro escolhido manualmente fica fixo; o restante da disciplina e as
            // disciplinas subsequentes são reorganizados a partir dele.
            encontro.Fixar();
            encontro.RegistrarHistorico(
                "Encontro remanejado manualmente (data/horário fixados).",
                OrigemOperacao.Web,
                _usuarioContexto.UsuarioId);
            await _encontros.SalvarAsync(ct);

            await _reorganizacao.ReorganizarCadeiaAsync(
                encontro.ProgramacaoId,
                reporCargaCancelada: false,
                ct);
        }, ct);
    }

    public async Task AlterarSituacaoAsync(
        int id,
        SituacaoEncontro situacao,
        string? chaveIdempotencia = null,
        CancellationToken ct = default)
    {
        var encontro = await _encontros.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Encontro");

        if (situacao == SituacaoEncontro.Cancelada)
        {
            if (encontro.Situacao == SituacaoEncontro.Cancelada)
            {
                return;
            }

            await _uow.ExecutarEmTransacaoAsync(async () =>
            {
                if (!string.IsNullOrWhiteSpace(chaveIdempotencia)
                    && !await _idempotencia.RegistrarAsync(chaveIdempotencia, EndpointSituacao, ct))
                {
                    throw new ConflitoException("Requisição já processada para esta chave de idempotência.");
                }

                encontro.MarcarCancelada();
                encontro.RegistrarHistorico(
                    "Situação alterada para Cancelada.",
                    OrigemOperacao.Web,
                    _usuarioContexto.UsuarioId);
                await _encontros.SalvarAsync(ct);

                var daProgramacao = await _encontros.ListarAsync(e => e.ProgramacaoId == encontro.ProgramacaoId, ct);
                var existeEncontroAtivoPosterior = daProgramacao.Any(e =>
                    e.Id != encontro.Id
                    && e.Situacao != SituacaoEncontro.Cancelada
                    && e.Situacao != SituacaoEncontro.Realizada
                    && e.Data >= encontro.Data);

                // Encontro cancelado que não é o último ativo tem a carga reposta na grade;
                // o cancelamento do último reduz o período e antecipa as disciplinas seguintes.
                await _reorganizacao.ReorganizarCadeiaAsync(
                    encontro.ProgramacaoId,
                    reporCargaCancelada: existeEncontroAtivoPosterior,
                    ct);
            }, ct);

            return;
        }

        switch (situacao)
        {
            case SituacaoEncontro.Programada:
                encontro.MarcarProgramada();
                break;
            case SituacaoEncontro.Realizada:
                encontro.MarcarRealizada();
                break;
            case SituacaoEncontro.Cancelada:
                encontro.MarcarCancelada();
                break;
            case SituacaoEncontro.Remarcada:
                encontro.MarcarRemarcada();
                break;
            case SituacaoEncontro.Pendente:
                encontro.MarcarPendente();
                break;
        }

        encontro.RegistrarHistorico(
            $"Situação alterada para {situacao}.",
            OrigemOperacao.Web,
            _usuarioContexto.UsuarioId);
        await _encontros.SalvarAsync(ct);
    }

    public async Task<IReadOnlyList<EncontroHistoricoResponse>> ObterHistoricoAsync(int id, CancellationToken ct = default)
        => (await _historicos.ListarAsync(h => h.EncontroId == id, ct))
            .OrderByDescending(h => h.DataHoraUtc)
            .Select(EncontroHistoricoResponse.De).ToList();
}
