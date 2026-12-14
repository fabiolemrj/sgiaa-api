using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Ambientes;
using SGIAA.Application.Ambientes.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/recursos")]
[Authorize]
public class RecursosController : ControllerBase
{
    private readonly IRecursoService _recursos;

    public RecursosController(IRecursoService recursos) => _recursos = recursos;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _recursos.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _recursos.ObterPorIdAsync(id, ct)) is { } recurso ? Ok(recurso) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarRecursoRequest request, CancellationToken ct)
    {
        var recurso = await _recursos.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = recurso.Id }, recurso);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarRecursoRequest request, CancellationToken ct)
    {
        await _recursos.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await _recursos.RemoverAsync(id, ct);
        return NoContent();
    }
}
