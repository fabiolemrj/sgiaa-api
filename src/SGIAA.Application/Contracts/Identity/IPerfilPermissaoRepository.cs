using SGIAA.Domain.Identity;

namespace SGIAA.Application.Contracts.Identity;

/// <summary>Contrato de persistência para a associação N:N entre perfis e permissões.</summary>
public interface IPerfilPermissaoRepository
{
    Task<IReadOnlyList<Permissao>> ListarPermissoesAsync(int perfilId, CancellationToken ct = default);

    Task<bool> PerfilExisteAsync(int perfilId, CancellationToken ct = default);

    Task<bool> PermissaoExisteAsync(int permissaoId, CancellationToken ct = default);

    Task VincularAsync(int perfilId, int permissaoId, CancellationToken ct = default);

    Task DesvincularAsync(int perfilId, int permissaoId, CancellationToken ct = default);
}
