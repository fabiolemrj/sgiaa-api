using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Identity.Dtos;

namespace SGIAA.Application.Identity;

public class UsuarioPerfilService : IUsuarioPerfilService
{
    private readonly IUsuarioPerfilRepository _vinculos;

    public UsuarioPerfilService(IUsuarioPerfilRepository vinculos) => _vinculos = vinculos;

    public async Task<IReadOnlyList<PerfilResponse>> ListarAsync(int usuarioId, CancellationToken ct = default)
    {
        if (!await _vinculos.UsuarioExisteAsync(usuarioId, ct))
        {
            throw new NaoEncontradoException("Usuário");
        }

        return (await _vinculos.ListarPerfisAsync(usuarioId, ct)).Select(PerfilResponse.De).ToList();
    }

    public async Task VincularAsync(int usuarioId, int perfilId, CancellationToken ct = default)
    {
        if (!await _vinculos.UsuarioExisteAsync(usuarioId, ct))
        {
            throw new NaoEncontradoException("Usuário");
        }

        if (!await _vinculos.PerfilExisteAsync(perfilId, ct))
        {
            throw new NaoEncontradoException("Perfil");
        }

        await _vinculos.VincularAsync(usuarioId, perfilId, ct);
    }

    public async Task DesvincularAsync(int usuarioId, int perfilId, CancellationToken ct = default)
    {
        if (!await _vinculos.UsuarioExisteAsync(usuarioId, ct))
        {
            throw new NaoEncontradoException("Usuário");
        }

        await _vinculos.DesvincularAsync(usuarioId, perfilId, ct);
    }
}
