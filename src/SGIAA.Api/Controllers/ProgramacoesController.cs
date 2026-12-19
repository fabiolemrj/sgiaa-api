using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Agenda;
using SGIAA.Application.Agenda.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/programacoes")]
[Authorize]
public class ProgramacoesController : ControllerBase
{
    private readonly IProgramacaoService _programacoes;
    private readonly ICalendarGenerationService _geracao;

    public ProgramacoesController(IProgramacaoService programacoes, ICalendarGenerationService geracao)
    {
        _programacoes = programacoes;
        _geracao = geracao;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? turmaId, CancellationToken ct)
        => Ok(await _programacoes.ListarAsync(turmaId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _programacoes.ObterPorIdAsync(id, ct)) is { } programacao ? Ok(programacao) : NotFound();

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarProgramacaoRequest request, CancellationToken ct)
    {
        var programacao = await _programacoes.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = programacao.Id }, programacao);
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarProgramacaoRequest request, CancellationToken ct)
    {
        await _programacoes.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await _programacoes.RemoverAsync(id, ct);
        return NoContent();
    }

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost("{id:int}/gerar-previa")]
    public async Task<IActionResult> GerarPrevia(int id, CancellationToken ct)
        => Ok(await _geracao.GerarPreviaAsync(id, ct));

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost("{id:int}/confirmar-geracao")]
    public async Task<IActionResult> ConfirmarGeracao(int id, CancellationToken ct)
        => Ok(await _geracao.ConfirmarGeracaoAsync(id, ct));

    [PermissionAuthorize(Permissoes.RegistrosGerenciar)]
    [HttpPost("{id:int}/recalcular-previa")]
    public async Task<IActionResult> RecalcularPrevia(int id, CancellationToken ct)
        => Ok(await _geracao.RecalcularPreviaAsync(id, ct));
}
