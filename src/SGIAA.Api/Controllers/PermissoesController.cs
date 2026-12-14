using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Identity;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/permissoes")]
[PermissionAuthorize(Permissoes.UsuariosAdministrar)]
public class PermissoesController : ControllerBase
{
    private readonly IPermissaoService _permissoes;

    public PermissoesController(IPermissaoService permissoes) => _permissoes = permissoes;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _permissoes.ListarAsync(ct));
}
