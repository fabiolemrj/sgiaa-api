using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores/{instrutorId:int}/disponibilidades")]
[Authorize]
public class InstrutorDisponibilidadesController : ControllerBase
{
    private readonly IInstrutorDisponibilidadeService _disponibilidades;

    public InstrutorDisponibilidadesController(IInstrutorDisponibilidadeService disponibilidades) => _disponibilidades = disponibilidades;

    [HttpGet]
    public async Task<IActionResult> Listar(int instrutorId, CancellationToken ct)
        => Ok(await _disponibilidades.ListarAsync(instrutorId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int instrutorId, int id, CancellationToken ct)
        => (await _disponibilidades.ObterPorIdAsync(instrutorId, id, ct)) is { } disponibilidade ? Ok(disponibilidade) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar(int instrutorId, [FromBody] CriarInstrutorDisponibilidadeRequest request, CancellationToken ct)
    {
        var disponibilidade = await _disponibilidades.CriarAsync(instrutorId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { instrutorId, id = disponibilidade.Id }, disponibilidade);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int instrutorId, int id, [FromBody] AtualizarInstrutorDisponibilidadeRequest request, CancellationToken ct)
    {
        await _disponibilidades.AtualizarAsync(instrutorId, id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int instrutorId, int id, CancellationToken ct)
    {
        await _disponibilidades.RemoverAsync(instrutorId, id, ct);
        return NoContent();
    }
}
