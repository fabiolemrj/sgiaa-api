using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores")]
[Authorize]
public class InstrutoresController : ControllerBase
{
    private readonly IInstrutorService _instrutores;

    public InstrutoresController(IInstrutorService instrutores) => _instrutores = instrutores;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
        => Ok(await _instrutores.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
    {
        var instrutor = await _instrutores.ObterPorIdAsync(id, ct);
        return instrutor is null ? NotFound() : Ok(instrutor);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarInstrutorRequest request, CancellationToken ct)
    {
        var instrutor = await _instrutores.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = instrutor.Id }, instrutor);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarInstrutorRequest request, CancellationToken ct)
    {
        await _instrutores.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _instrutores.InativarAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/ativar")]
    public async Task<IActionResult> Ativar(int id, CancellationToken ct)
    {
        await _instrutores.AtivarAsync(id, ct);
        return NoContent();
    }
}
