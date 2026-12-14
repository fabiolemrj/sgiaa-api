using SGIAA.Domain.Identity;

namespace SGIAA.Application.Contracts.Identity;

/// <summary>Contrato de persistência para a associação N:N entre usuários e perfis.</summary>
public interface IUsuarioPerfilRepository
{
    Task<IReadOnlyList<Perfil>> ListarPerfisAsync(int usuarioId, CancellationToken ct = default);

    Task<bool> UsuarioExisteAsync(int usuarioId, CancellationToken ct = default);

    Task<bool> PerfilExisteAsync(int perfilId, CancellationToken ct = default);

    Task VincularAsync(int usuarioId, int perfilId, CancellationToken ct = default);

    Task DesvincularAsync(int usuarioId, int perfilId, CancellationToken ct = default);
}
