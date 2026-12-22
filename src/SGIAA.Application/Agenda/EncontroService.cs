using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

public class EncontroService : IEncontroService
{
    private readonly IRepository<Encontro> _encontros;
    private readonly IRepository<EncontroHistorico> _historicos;
    private readonly IRepository<Programacao> _programacoes;
    private readonly IUsuarioContextoService _usuarioContexto;
    private readonly ScheduleConflictValidator _conflito;

    public EncontroService(
        IRepository<Encontro> encontros,
        IRepository<EncontroHistorico> historicos,
        IRepository<Programacao> programacoes,
        IUsuarioContextoService usuarioContexto,
        ScheduleConflictValidator conflito)
    {
        _encontros = encontros;
        _historicos = historicos;
        _programacoes = programacoes;
        _usuarioContexto = usuarioContexto;
        _conflito = conflito;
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

    public async Task RemanejarAsync(int id, AtualizarEncontroRequest request, CancellationToken ct = default)
    {
        var encontro = await _encontros.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Encontro");

        if (request.InstrutorId is { } instrutorId && instrutorId != encontro.InstrutorId)
        {
            var programacao = await _programacoes.ObterPorIdAsync(encontro.ProgramacaoId, ct)
                ?? throw new NaoEncontradoException("Programação");
            await _conflito.ValidarAlocacaoInstrutorAsync(instrutorId, programacao.DisciplinaId, ct);
        }

        encontro.Remanejar(request.Data, request.HoraInicio, request.HoraFim);
        encontro.TrocarInstrutor(request.InstrutorId);
        encontro.TrocarAmbiente(request.AmbienteId);
        encontro.RegistrarHistorico("Encontro remanejado (data/horário/recursos).", OrigemOperacao.Web, _usuarioContexto.UsuarioId);

        await _encontros.SalvarAsync(ct);
    }

    public async Task AlterarSituacaoAsync(int id, SituacaoEncontro situacao, CancellationToken ct = default)
    {
        var encontro = await _encontros.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Encontro");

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
