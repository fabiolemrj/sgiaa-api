using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;

namespace SGIAA.Application.Agenda;

public class ProgramacaoService : IProgramacaoService
{
    private readonly IRepository<Programacao> _programacoes;

    public ProgramacaoService(IRepository<Programacao> programacoes) => _programacoes = programacoes;

    public async Task<IReadOnlyList<ProgramacaoResponse>> ListarAsync(int? turmaId = null, CancellationToken ct = default)
    {
        var programacoes = turmaId is null
            ? await _programacoes.ListarAsync(ct)
            : await _programacoes.ListarAsync(p => p.TurmaId == turmaId, ct);

        return programacoes.Select(ProgramacaoResponse.De).ToList();
    }

    public async Task<ProgramacaoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var programacao = await _programacoes.ObterPorIdAsync(id, ct);
        return programacao is null ? null : ProgramacaoResponse.De(programacao);
    }

    public async Task<ProgramacaoResponse> CriarAsync(CriarProgramacaoRequest request, CancellationToken ct = default)
    {
        var programacao = new Programacao(
            request.CursoId,
            request.ModuloId,
            request.DisciplinaId,
            request.TurmaId,
            request.InstrutorId,
            request.AmbienteId,
            request.DataInicial,
            request.DataFinal,
            request.DiasSemana,
            request.HoraInicio,
            request.HoraFim);

        await _programacoes.AdicionarAsync(programacao, ct);
        return ProgramacaoResponse.De(programacao);
    }

    public async Task AtualizarAsync(int id, AtualizarProgramacaoRequest request, CancellationToken ct = default)
    {
        var programacao = await _programacoes.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Programação");

        programacao.Atualizar(
            request.InstrutorId,
            request.AmbienteId,
            request.DataInicial,
            request.DataFinal,
            request.DiasSemana,
            request.HoraInicio,
            request.HoraFim);

        await _programacoes.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int id, CancellationToken ct = default)
    {
        var programacao = await _programacoes.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Programação");

        await _programacoes.RemoverAsync(programacao, ct);
    }
}
