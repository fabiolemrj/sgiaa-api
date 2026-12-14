using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Identity;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/usuarios/{usuarioId:int}/perfis")]
[PermissionAuthorize(Permissoes.UsuariosAdministrar)]
public class UsuarioPerfisController : ControllerBase
{
    private readonly IUsuarioPerfilService _vinculos;

    public UsuarioPerfisController(IUsuarioPerfilService vinculos) => _vinculos = vinculos;

    [HttpGet]
    public async Task<IActionResult> Listar(int usuarioId, CancellationToken ct)
        => Ok(await _vinculos.ListarAsync(usuarioId, ct));

    [HttpPost]
    public async Task<IActionResult> Vincular(int usuarioId, [FromBody] VincularPerfilRequest request, CancellationToken ct)
    {
        await _vinculos.VincularAsync(usuarioId, request.PerfilId, ct);
        return NoContent();
    }

    [HttpDelete("{perfilId:int}")]
    public async Task<IActionResult> Desvincular(int usuarioId, int perfilId, CancellationToken ct)
    {
        await _vinculos.DesvincularAsync(usuarioId, perfilId, ct);
        return NoContent();
    }
}
