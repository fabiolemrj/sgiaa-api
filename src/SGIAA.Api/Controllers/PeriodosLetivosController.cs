using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.PeriodosLetivos;
using SGIAA.Application.PeriodosLetivos.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/periodos-letivos")]
[Authorize]
public class PeriodosLetivosController : ControllerBase
{
    private readonly IPeriodoLetivoService _periodos;

    public PeriodosLetivosController(IPeriodoLetivoService periodos) => _periodos = periodos;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _periodos.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _periodos.ObterPorIdAsync(id, ct)) is { } periodo ? Ok(periodo) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPeriodoLetivoRequest request, CancellationToken ct)
    {
        var periodo = await _periodos.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = periodo.Id }, periodo);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarPeriodoLetivoRequest request, CancellationToken ct)
    {
        await _periodos.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _periodos.InativarAsync(id, ct);
        return NoContent();
    }
}
