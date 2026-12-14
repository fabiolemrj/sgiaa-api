using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorQualificacaoService
{
    Task<IReadOnlyList<InstrutorQualificacaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default);

    Task<InstrutorQualificacaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default);

    Task<InstrutorQualificacaoResponse> CriarAsync(int instrutorId, CriarInstrutorQualificacaoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorQualificacaoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default);
}
