using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorCertificacaoService
{
    Task<IReadOnlyList<InstrutorCertificacaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default);

    Task<InstrutorCertificacaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default);

    Task<InstrutorCertificacaoResponse> CriarAsync(int instrutorId, CriarInstrutorCertificacaoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorCertificacaoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default);
}
