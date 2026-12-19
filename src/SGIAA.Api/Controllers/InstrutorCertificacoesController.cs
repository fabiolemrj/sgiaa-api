using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/instrutores/{instrutorId:int}/certificacoes")]
[Authorize]
public class InstrutorCertificacoesController : ControllerBase
{
    private readonly IInstrutorCertificacaoService _certificacoes;

    public InstrutorCertificacoesController(IInstrutorCertificacaoService certificacoes) => _certificacoes = certificacoes;

    [HttpGet]
    public async Task<IActionResult> Listar(int instrutorId, CancellationToken ct)
        => Ok(await _certificacoes.ListarAsync(instrutorId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int instrutorId, int id, CancellationToken ct)
        => (await _certificacoes.ObterPorIdAsync(instrutorId, id, ct)) is { } certificacao ? Ok(certificacao) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar(int instrutorId, [FromBody] CriarInstrutorCertificacaoRequest request, CancellationToken ct)
    {
        var certificacao = await _certificacoes.CriarAsync(instrutorId, request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { instrutorId, id = certificacao.Id }, certificacao);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int instrutorId, int id, [FromBody] AtualizarInstrutorCertificacaoRequest request, CancellationToken ct)
    {
        await _certificacoes.AtualizarAsync(instrutorId, id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int instrutorId, int id, CancellationToken ct)
    {
        await _certificacoes.RemoverAsync(instrutorId, id, ct);
        return NoContent();
    }
}
