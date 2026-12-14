using SGIAA.Application.Identity.Dtos;

namespace SGIAA.Application.Identity;

public interface IPerfilPermissaoService
{
    Task<IReadOnlyList<PermissaoResponse>> ListarAsync(int perfilId, CancellationToken ct = default);

    Task VincularAsync(int perfilId, int permissaoId, CancellationToken ct = default);

    Task DesvincularAsync(int perfilId, int permissaoId, CancellationToken ct = default);
}
