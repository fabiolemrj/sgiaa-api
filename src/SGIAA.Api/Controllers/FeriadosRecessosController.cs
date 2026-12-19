using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.FeriadosRecessos;
using SGIAA.Application.FeriadosRecessos.Dtos;
using SGIAA.Domain.Authorization;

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

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarFeriadoRecessoRequest request, CancellationToken ct)
    {
        var feriado = await _feriados.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = feriado.Id }, feriado);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarFeriadoRecessoRequest request, CancellationToken ct)
    {
        await _feriados.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await _feriados.RemoverAsync(id, ct);
        return NoContent();
    }
}
