using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores/{instrutorId:int}/aptidoes")]
[Authorize]
public class InstrutorAptidoesController : ControllerBase
{
    private readonly IInstrutorDisciplinaAptidaoService _aptidoes;

    public InstrutorAptidoesController(IInstrutorDisciplinaAptidaoService aptidoes) => _aptidoes = aptidoes;

    [HttpGet]
    public async Task<IActionResult> Listar(int instrutorId, CancellationToken ct)
        => Ok(await _aptidoes.ListarAsync(instrutorId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int instrutorId, int id, CancellationToken ct)
        => (await _aptidoes.ObterPorIdAsync(instrutorId, id, ct)) is { } aptidao ? Ok(aptidao) : NotFound();

    [PermissionAuthorize(Permissoes.InstrutorAptidaoAlterar)]
    [HttpPost]
    public async Task<IActionResult> Criar(int instrutorId, [FromBody] CriarInstrutorDisciplinaAptidaoRequest request, CancellationToken ct)
    {
        var aptidao = await _aptidoes.CriarAsync(instrutorId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { instrutorId, id = aptidao.Id }, aptidao);
    }

    [PermissionAuthorize(Permissoes.InstrutorAptidaoAlterar)]
    [HttpPut("{id:int}/avaliar")]
    public async Task<IActionResult> Avaliar(int instrutorId, int id, [FromBody] AvaliarInstrutorDisciplinaAptidaoRequest request, CancellationToken ct)
    {
        await _aptidoes.AvaliarAsync(instrutorId, id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.InstrutorAptidaoAlterar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int instrutorId, int id, CancellationToken ct)
    {
        await _aptidoes.RemoverAsync(instrutorId, id, ct);
        return NoContent();
    }
}
