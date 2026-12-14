using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorFormacaoService
{
    Task<IReadOnlyList<InstrutorFormacaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default);

    Task<InstrutorFormacaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default);

    Task<InstrutorFormacaoResponse> CriarAsync(int instrutorId, CriarInstrutorFormacaoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorFormacaoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default);
}
