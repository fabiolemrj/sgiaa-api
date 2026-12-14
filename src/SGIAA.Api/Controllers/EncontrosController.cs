using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Agenda;
using SGIAA.Application.Agenda.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/encontros")]
[Authorize]
public class EncontrosController : ControllerBase
{
    private readonly IEncontroService _encontros;

    public EncontrosController(IEncontroService encontros) => _encontros = encontros;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? programacaoId, CancellationToken ct)
        => Ok(await _encontros.ListarAsync(programacaoId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _encontros.ObterPorIdAsync(id, ct)) is { } encontro ? Ok(encontro) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarEncontroRequest request, CancellationToken ct)
    {
        var encontro = await _encontros.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = encontro.Id }, encontro);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Remanejar(int id, [FromBody] AtualizarEncontroRequest request, CancellationToken ct)
    {
        await _encontros.RemanejarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/situacao")]
    public async Task<IActionResult> AlterarSituacao(int id, [FromBody] AlterarSituacaoRequest request, CancellationToken ct)
    {
        await _encontros.AlterarSituacaoAsync(id, request.Situacao, ct);
        return NoContent();
    }

    [HttpGet("{id:int}/historico")]
    public async Task<IActionResult> ObterHistorico(int id, CancellationToken ct)
        => Ok(await _encontros.ObterHistoricoAsync(id, ct));
}
