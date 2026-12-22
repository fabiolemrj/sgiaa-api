using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorService
{
    Task<InstrutorResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<InstrutorResponse>> ListarAsync(CancellationToken ct = default);

    Task<IReadOnlyList<InstrutorResponse>> ListarAptosPorDisciplinaAsync(int disciplinaId, CancellationToken ct = default);

    Task<InstrutorResponse> CriarAsync(CriarInstrutorRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarInstrutorRequest request, CancellationToken ct = default);

    Task InativarAsync(int id, CancellationToken ct = default);

    Task AtivarAsync(int id, CancellationToken ct = default);
}
