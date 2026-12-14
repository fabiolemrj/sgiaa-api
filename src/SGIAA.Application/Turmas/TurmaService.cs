using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Turmas.Dtos;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Turmas;

public class TurmaService : ITurmaService
{
    private readonly IRepository<Turma> _turmas;

    public TurmaService(IRepository<Turma> turmas) => _turmas = turmas;

    public async Task<TurmaResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var turma = await _turmas.ObterPorIdAsync(id, ct);
        return turma is null ? null : TurmaResponse.De(turma);
    }

    public async Task<IReadOnlyList<TurmaResponse>> ListarAsync(CancellationToken ct = default)
        => (await _turmas.ListarAsync(ct)).Select(TurmaResponse.De).ToList();

    public async Task<TurmaResponse> CriarAsync(CriarTurmaRequest request, CancellationToken ct = default)
    {
        var turma = new Turma(
            request.Codigo,
            request.CursoId,
            request.DataInicio,
            request.DataFim,
            request.QuantidadeAlunos,
            request.PeriodoLetivoId);

        await _turmas.AdicionarAsync(turma, ct);
        return TurmaResponse.De(turma);
    }

    public async Task AtualizarAsync(int id, AtualizarTurmaRequest request, CancellationToken ct = default)
    {
        var turma = await _turmas.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Turma");

        turma.Atualizar(request.Codigo, request.DataInicio, request.DataFim, request.QuantidadeAlunos, request.PeriodoLetivoId);
        await _turmas.SalvarAsync(ct);
    }

    public async Task CancelarAsync(int id, CancellationToken ct = default)
    {
        var turma = await _turmas.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Turma");

        turma.Cancelar();
        await _turmas.SalvarAsync(ct);
    }
}
