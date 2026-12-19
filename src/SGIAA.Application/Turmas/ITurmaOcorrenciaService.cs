using SGIAA.Application.Turmas.Dtos;

namespace SGIAA.Application.Turmas;

public interface ITurmaOcorrenciaService
{
    Task<IReadOnlyList<TurmaOcorrenciaResponse>> ListarAsync(int turmaId, CancellationToken ct = default);

    Task<TurmaOcorrenciaResponse?> ObterPorIdAsync(int turmaId, int id, CancellationToken ct = default);

    Task<TurmaOcorrenciaResponse> CriarAsync(int turmaId, CriarTurmaOcorrenciaRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int turmaId, int id, AtualizarTurmaOcorrenciaRequest request, CancellationToken ct = default);

    Task RemoverAsync(int turmaId, int id, CancellationToken ct = default);
}
