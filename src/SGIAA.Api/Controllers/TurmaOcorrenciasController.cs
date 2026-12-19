using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Turmas;
using SGIAA.Application.Turmas.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/turmas/{turmaId:int}/ocorrencias")]
[Authorize]
public class TurmaOcorrenciasController : ControllerBase
{
    private readonly ITurmaOcorrenciaService _ocorrencias;

    public TurmaOcorrenciasController(ITurmaOcorrenciaService ocorrencias) => _ocorrencias = ocorrencias;

    [HttpGet]
    public async Task<IActionResult> Listar(int turmaId, CancellationToken ct)
        => Ok(await _ocorrencias.ListarAsync(turmaId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int turmaId, int id, CancellationToken ct)
        => (await _ocorrencias.ObterPorIdAsync(turmaId, id, ct)) is { } ocorrencia ? Ok(ocorrencia) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar(int turmaId, [FromBody] CriarTurmaOcorrenciaRequest request, CancellationToken ct)
    {
        var ocorrencia = await _ocorrencias.CriarAsync(turmaId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { turmaId, id = ocorrencia.Id }, ocorrencia);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int turmaId, int id, [FromBody] AtualizarTurmaOcorrenciaRequest request, CancellationToken ct)
    {
        await _ocorrencias.AtualizarAsync(turmaId, id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int turmaId, int id, CancellationToken ct)
    {
        await _ocorrencias.RemoverAsync(turmaId, id, ct);
        return NoContent();
    }
}
