using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores/{instrutorId:int}/experiencias")]
[Authorize]
public class InstrutorExperienciasController : ControllerBase
{
    private readonly IInstrutorExperienciaService _experiencias;

    public InstrutorExperienciasController(IInstrutorExperienciaService experiencias) => _experiencias = experiencias;

    [HttpGet]
    public async Task<IActionResult> Listar(int instrutorId, CancellationToken ct)
        => Ok(await _experiencias.ListarAsync(instrutorId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int instrutorId, int id, CancellationToken ct)
        => (await _experiencias.ObterPorIdAsync(instrutorId, id, ct)) is { } experiencia ? Ok(experiencia) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar(int instrutorId, [FromBody] CriarInstrutorExperienciaRequest request, CancellationToken ct)
    {
        var experiencia = await _experiencias.CriarAsync(instrutorId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { instrutorId, id = experiencia.Id }, experiencia);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int instrutorId, int id, [FromBody] AtualizarInstrutorExperienciaRequest request, CancellationToken ct)
    {
        await _experiencias.AtualizarAsync(instrutorId, id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int instrutorId, int id, CancellationToken ct)
    {
        await _experiencias.RemoverAsync(instrutorId, id, ct);
        return NoContent();
    }
}
