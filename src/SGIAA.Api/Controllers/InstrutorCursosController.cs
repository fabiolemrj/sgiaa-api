using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores/{instrutorId:int}/cursos")]
[Authorize]
public class InstrutorCursosController : ControllerBase
{
    private readonly IInstrutorCursoService _cursos;

    public InstrutorCursosController(IInstrutorCursoService cursos) => _cursos = cursos;

    [HttpGet]
    public async Task<IActionResult> Listar(int instrutorId, CancellationToken ct)
        => Ok(await _cursos.ListarAsync(instrutorId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int instrutorId, int id, CancellationToken ct)
        => (await _cursos.ObterPorIdAsync(instrutorId, id, ct)) is { } curso ? Ok(curso) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar(int instrutorId, [FromBody] CriarInstrutorCursoRequest request, CancellationToken ct)
    {
        var curso = await _cursos.CriarAsync(instrutorId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { instrutorId, id = curso.Id }, curso);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int instrutorId, int id, [FromBody] AtualizarInstrutorCursoRequest request, CancellationToken ct)
    {
        await _cursos.AtualizarAsync(instrutorId, id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int instrutorId, int id, CancellationToken ct)
    {
        await _cursos.RemoverAsync(instrutorId, id, ct);
        return NoContent();
    }
}
