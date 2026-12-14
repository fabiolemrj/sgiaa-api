using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.FeriadosRecessos;
using SGIAA.Application.FeriadosRecessos.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/feriados-recessos")]
[Authorize]
public class FeriadosRecessosController : ControllerBase
{
    private readonly IFeriadoRecessoService _feriados;

    public FeriadosRecessosController(IFeriadoRecessoService feriados) => _feriados = feriados;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _feriados.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _feriados.ObterPorIdAsync(id, ct)) is { } feriado ? Ok(feriado) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarFeriadoRecessoRequest request, CancellationToken ct)
    {
        var feriado = await _feriados.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = feriado.Id }, feriado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarFeriadoRecessoRequest request, CancellationToken ct)
    {
        await _feriados.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await _feriados.RemoverAsync(id, ct);
        return NoContent();
    }
}
