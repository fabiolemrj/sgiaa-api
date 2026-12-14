using SGIAA.Domain.Identity;

namespace SGIAA.Application.Contracts.Identity;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default);

    Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<string>> ObterPermissoesAsync(int usuarioId, CancellationToken ct = default);

    Task AdicionarAsync(Usuario usuario, CancellationToken ct = default);

    Task AdicionarRefreshTokenAsync(RefreshToken token, CancellationToken ct = default);

    Task<RefreshToken?> ObterRefreshTokenAsync(string token, CancellationToken ct = default);
}
