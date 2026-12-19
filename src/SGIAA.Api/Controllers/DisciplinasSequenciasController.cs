using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Academico;
using SGIAA.Application.Academico.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/cursos/{cursoId:int}/sequencias")]
[Authorize]
public class DisciplinasSequenciasController : ControllerBase
{
    private readonly IDisciplinaSequenciaService _sequencias;

    public DisciplinasSequenciasController(IDisciplinaSequenciaService sequencias) => _sequencias = sequencias;

    [HttpGet]
    public async Task<IActionResult> Listar(int cursoId, CancellationToken ct)
        => Ok(await _sequencias.ListarAsync(cursoId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int cursoId, int id, CancellationToken ct)
        => (await _sequencias.ObterPorIdAsync(cursoId, id, ct)) is { } sequencia ? Ok(sequencia) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar(int cursoId, [FromBody] CriarDisciplinaSequenciaRequest request, CancellationToken ct)
    {
        var sequencia = await _sequencias.CriarAsync(cursoId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { cursoId, id = sequencia.Id }, sequencia);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int cursoId, int id, [FromBody] AtualizarDisciplinaSequenciaRequest request, CancellationToken ct)
    {
        await _sequencias.AtualizarAsync(cursoId, id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int cursoId, int id, CancellationToken ct)
    {
        await _sequencias.RemoverAsync(cursoId, id, ct);
        return NoContent();
    }
}
