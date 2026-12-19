using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Ambientes;
using SGIAA.Application.Ambientes.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/ambientes/{ambienteId:int}/recursos")]
[Authorize]
public class AmbienteRecursosController : ControllerBase
{
    private readonly IAmbienteRecursoService _vinculos;

    public AmbienteRecursosController(IAmbienteRecursoService vinculos) => _vinculos = vinculos;

    [HttpGet]
    public async Task<IActionResult> Listar(int ambienteId, CancellationToken ct)
        => Ok(await _vinculos.ListarAsync(ambienteId, ct));

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Vincular(int ambienteId, [FromBody] VincularRecursoRequest request, CancellationToken ct)
    {
        await _vinculos.VincularAsync(ambienteId, request.RecursoId, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{recursoId:int}")]
    public async Task<IActionResult> Desvincular(int ambienteId, int recursoId, CancellationToken ct)
    {
        await _vinculos.DesvincularAsync(ambienteId, recursoId, ct);
        return NoContent();
    }
}
