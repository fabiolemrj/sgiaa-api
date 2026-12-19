using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Disciplinas;
using SGIAA.Application.Disciplinas.Dtos;
using SGIAA.Domain.Authorization;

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

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarDisciplinaRequest request, CancellationToken ct)
    {
        var disciplina = await _disciplinas.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = disciplina.Id }, disciplina);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarDisciplinaRequest request, CancellationToken ct)
    {
        await _disciplinas.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _disciplinas.InativarAsync(id, ct);
        return NoContent();
    }
}
