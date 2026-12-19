using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Ambientes;
using SGIAA.Application.Ambientes.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/ambientes")]
[Authorize]
public class AmbientesController : ControllerBase
{
    private readonly IAmbienteService _ambientes;

    public AmbientesController(IAmbienteService ambientes) => _ambientes = ambientes;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _ambientes.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _ambientes.ObterPorIdAsync(id, ct)) is { } ambiente ? Ok(ambiente) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarAmbienteRequest request, CancellationToken ct)
    {
        var ambiente = await _ambientes.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = ambiente.Id }, ambiente);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarAmbienteRequest request, CancellationToken ct)
    {
        await _ambientes.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _ambientes.InativarAsync(id, ct);
        return NoContent();
    }
}
