using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Turmas;
using SGIAA.Application.Turmas.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/turmas")]
[Authorize]
public class TurmasController : ControllerBase
{
    private readonly ITurmaService _turmas;

    public TurmasController(ITurmaService turmas) => _turmas = turmas;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _turmas.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _turmas.ObterPorIdAsync(id, ct)) is { } turma ? Ok(turma) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarTurmaRequest request, CancellationToken ct)
    {
        var turma = await _turmas.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = turma.Id }, turma);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarTurmaRequest request, CancellationToken ct)
    {
        await _turmas.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancelar(int id, CancellationToken ct)
    {
        await _turmas.CancelarAsync(id, ct);
        return NoContent();
    }
}
