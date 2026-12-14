using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Identity.Dtos;

namespace SGIAA.Application.Identity;

public class PerfilPermissaoService : IPerfilPermissaoService
{
    private readonly IPerfilPermissaoRepository _vinculos;

    public PerfilPermissaoService(IPerfilPermissaoRepository vinculos) => _vinculos = vinculos;

    public async Task<IReadOnlyList<PermissaoResponse>> ListarAsync(int perfilId, CancellationToken ct = default)
    {
        if (!await _vinculos.PerfilExisteAsync(perfilId, ct))
        {
            throw new NaoEncontradoException("Perfil");
        }

        return (await _vinculos.ListarPermissoesAsync(perfilId, ct)).Select(PermissaoResponse.De).ToList();
    }

    public async Task VincularAsync(int perfilId, int permissaoId, CancellationToken ct = default)
    {
        if (!await _vinculos.PerfilExisteAsync(perfilId, ct))
        {
            throw new NaoEncontradoException("Perfil");
        }

        if (!await _vinculos.PermissaoExisteAsync(permissaoId, ct))
        {
            throw new NaoEncontradoException("Permissão");
        }

        await _vinculos.VincularAsync(perfilId, permissaoId, ct);
    }

    public async Task DesvincularAsync(int perfilId, int permissaoId, CancellationToken ct = default)
    {
        if (!await _vinculos.PerfilExisteAsync(perfilId, ct))
        {
            throw new NaoEncontradoException("Perfil");
        }

        await _vinculos.DesvincularAsync(perfilId, permissaoId, ct);
    }
}
