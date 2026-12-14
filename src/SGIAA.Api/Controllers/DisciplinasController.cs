using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Disciplinas;
using SGIAA.Application.Disciplinas.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/disciplinas")]
[Authorize]
public class DisciplinasController : ControllerBase
{
    private readonly IDisciplinaService _disciplinas;

    public DisciplinasController(IDisciplinaService disciplinas) => _disciplinas = disciplinas;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _disciplinas.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _disciplinas.ObterPorIdAsync(id, ct)) is { } disciplina ? Ok(disciplina) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarDisciplinaRequest request, CancellationToken ct)
    {
        var disciplina = await _disciplinas.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = disciplina.Id }, disciplina);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarDisciplinaRequest request, CancellationToken ct)
    {
        await _disciplinas.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _disciplinas.InativarAsync(id, ct);
        return NoContent();
    }
}
