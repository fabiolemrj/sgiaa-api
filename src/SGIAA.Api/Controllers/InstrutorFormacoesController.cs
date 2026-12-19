using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores/{instrutorId:int}/formacoes")]
[Authorize]
public class InstrutorFormacoesController : ControllerBase
{
    private readonly IInstrutorFormacaoService _formacoes;

    public InstrutorFormacoesController(IInstrutorFormacaoService formacoes) => _formacoes = formacoes;

    [HttpGet]
    public async Task<IActionResult> Listar(int instrutorId, CancellationToken ct)
        => Ok(await _formacoes.ListarAsync(instrutorId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int instrutorId, int id, CancellationToken ct)
        => (await _formacoes.ObterPorIdAsync(instrutorId, id, ct)) is { } formacao ? Ok(formacao) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar(int instrutorId, [FromBody] CriarInstrutorFormacaoRequest request, CancellationToken ct)
    {
        var formacao = await _formacoes.CriarAsync(instrutorId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { instrutorId, id = formacao.Id }, formacao);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int instrutorId, int id, [FromBody] AtualizarInstrutorFormacaoRequest request, CancellationToken ct)
    {
        await _formacoes.AtualizarAsync(instrutorId, id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int instrutorId, int id, CancellationToken ct)
    {
        await _formacoes.RemoverAsync(instrutorId, id, ct);
        return NoContent();
    }
}
