using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Cursos;
using SGIAA.Application.Cursos.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/cursos")]
[Authorize]
public class CursosController : ControllerBase
{
    private readonly ICursoService _cursos;

    public CursosController(ICursoService cursos) => _cursos = cursos;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
        => Ok(await _cursos.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
    {
        var curso = await _cursos.ObterPorIdAsync(id, ct);
        return curso is null ? NotFound() : Ok(curso);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarCursoRequest request, CancellationToken ct)
    {
        var curso = await _cursos.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = curso.Id }, curso);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarCursoRequest request, CancellationToken ct)
    {
        await _cursos.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _cursos.InativarAsync(id, ct);
        return NoContent();
    }
}
