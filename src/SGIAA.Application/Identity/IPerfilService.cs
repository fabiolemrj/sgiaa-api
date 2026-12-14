using SGIAA.Application.Identity.Dtos;

namespace SGIAA.Application.Identity;

public interface IPerfilService
{
    Task<IReadOnlyList<PerfilResponse>> ListarAsync(CancellationToken ct = default);

    Task<PerfilResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<PerfilResponse> CriarAsync(CriarPerfilRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarPerfilRequest request, CancellationToken ct = default);

    Task RemoverAsync(int id, CancellationToken ct = default);
}
