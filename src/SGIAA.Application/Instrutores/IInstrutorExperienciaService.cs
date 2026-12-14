using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorExperienciaService
{
    Task<IReadOnlyList<InstrutorExperienciaResponse>> ListarAsync(int instrutorId, CancellationToken ct = default);

    Task<InstrutorExperienciaResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default);

    Task<InstrutorExperienciaResponse> CriarAsync(int instrutorId, CriarInstrutorExperienciaRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorExperienciaRequest request, CancellationToken ct = default);

    Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default);
}
