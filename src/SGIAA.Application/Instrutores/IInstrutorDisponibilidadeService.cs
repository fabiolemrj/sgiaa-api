using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorDisponibilidadeService
{
    Task<IReadOnlyList<InstrutorDisponibilidadeResponse>> ListarAsync(int instrutorId, CancellationToken ct = default);

    Task<InstrutorDisponibilidadeResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default);

    Task<InstrutorDisponibilidadeResponse> CriarAsync(int instrutorId, CriarInstrutorDisponibilidadeRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorDisponibilidadeRequest request, CancellationToken ct = default);

    Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default);
}
