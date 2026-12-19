using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores/{instrutorId:int}/qualificacoes")]
[Authorize]
public class InstrutorQualificacoesController : ControllerBase
{
    private readonly IInstrutorQualificacaoService _qualificacoes;

    public InstrutorQualificacoesController(IInstrutorQualificacaoService qualificacoes) => _qualificacoes = qualificacoes;

    [HttpGet]
    public async Task<IActionResult> Listar(int instrutorId, CancellationToken ct)
        => Ok(await _qualificacoes.ListarAsync(instrutorId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int instrutorId, int id, CancellationToken ct)
        => (await _qualificacoes.ObterPorIdAsync(instrutorId, id, ct)) is { } qualificacao ? Ok(qualificacao) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar(int instrutorId, [FromBody] CriarInstrutorQualificacaoRequest request, CancellationToken ct)
    {
        var qualificacao = await _qualificacoes.CriarAsync(instrutorId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { instrutorId, id = qualificacao.Id }, qualificacao);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int instrutorId, int id, [FromBody] AtualizarInstrutorQualificacaoRequest request, CancellationToken ct)
    {
        await _qualificacoes.AtualizarAsync(instrutorId, id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int instrutorId, int id, CancellationToken ct)
    {
        await _qualificacoes.RemoverAsync(instrutorId, id, ct);
        return NoContent();
    }
}
