using SGIAA.Application.Turmas.Dtos;

namespace SGIAA.Application.Turmas;

public interface ITurmaService
{
    Task<TurmaResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<TurmaResponse>> ListarAsync(CancellationToken ct = default);

    Task<TurmaResponse> CriarAsync(CriarTurmaRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarTurmaRequest request, CancellationToken ct = default);

    Task CancelarAsync(int id, CancellationToken ct = default);
}
