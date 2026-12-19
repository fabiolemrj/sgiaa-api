using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Modulos;
using SGIAA.Application.Modulos.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/modulos")]
[Authorize]
public class ModulosController : ControllerBase
{
    private readonly IModuloService _modulos;

    public ModulosController(IModuloService modulos) => _modulos = modulos;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _modulos.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _modulos.ObterPorIdAsync(id, ct)) is { } modulo ? Ok(modulo) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarModuloRequest request, CancellationToken ct)
    {
        var modulo = await _modulos.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = modulo.Id }, modulo);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarModuloRequest request, CancellationToken ct)
    {
        await _modulos.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _modulos.InativarAsync(id, ct);
        return NoContent();
    }
}
