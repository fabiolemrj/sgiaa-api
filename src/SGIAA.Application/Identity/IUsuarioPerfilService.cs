using SGIAA.Application.Identity.Dtos;

namespace SGIAA.Application.Identity;

public interface IUsuarioPerfilService
{
    Task<IReadOnlyList<PerfilResponse>> ListarAsync(int usuarioId, CancellationToken ct = default);

    Task VincularAsync(int usuarioId, int perfilId, CancellationToken ct = default);

    Task DesvincularAsync(int usuarioId, int perfilId, CancellationToken ct = default);
}
