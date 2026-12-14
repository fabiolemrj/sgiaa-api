using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Identity;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/perfis/{perfilId:int}/permissoes")]
[PermissionAuthorize(Permissoes.UsuariosAdministrar)]
public class PerfilPermissoesController : ControllerBase
{
    private readonly IPerfilPermissaoService _vinculos;

    public PerfilPermissoesController(IPerfilPermissaoService vinculos) => _vinculos = vinculos;

    [HttpGet]
    public async Task<IActionResult> Listar(int perfilId, CancellationToken ct)
        => Ok(await _vinculos.ListarAsync(perfilId, ct));

    [HttpPost]
    public async Task<IActionResult> Vincular(int perfilId, [FromBody] VincularPermissaoRequest request, CancellationToken ct)
    {
        await _vinculos.VincularAsync(perfilId, request.PermissaoId, ct);
        return NoContent();
    }

    [HttpDelete("{permissaoId:int}")]
    public async Task<IActionResult> Desvincular(int perfilId, int permissaoId, CancellationToken ct)
    {
        await _vinculos.DesvincularAsync(perfilId, permissaoId, ct);
        return NoContent();
    }
}
