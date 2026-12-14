using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorCursoService
{
    Task<IReadOnlyList<InstrutorCursoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default);

    Task<InstrutorCursoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default);

    Task<InstrutorCursoResponse> CriarAsync(int instrutorId, CriarInstrutorCursoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorCursoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default);
}
