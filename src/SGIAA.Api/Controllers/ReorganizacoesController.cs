using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Agenda;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/agenda/reorganizacoes")]
[PermissionAuthorize(Permissoes.CalendarioReorganizarPeriodos)]
public class ReorganizacoesController : ControllerBase
{
    private readonly ICalendarReorganizationService _reorganizacao;

    public ReorganizacoesController(ICalendarReorganizationService reorganizacao) => _reorganizacao = reorganizacao;

    [HttpPost("previa")]
    public async Task<IActionResult> Previa([FromQuery] int programacaoId, CancellationToken ct)
        => Ok(await _reorganizacao.GerarPreviaAsync(programacaoId, ct));

    [HttpPost("confirmar")]
    public async Task<IActionResult> Confirmar([FromQuery] int programacaoId, CancellationToken ct)
        => Ok(await _reorganizacao.ConfirmarAsync(programacaoId, ChaveIdempotencia(), ct));

    private string? ChaveIdempotencia()
        => Request.Headers["Idempotency-Key"].FirstOrDefault();
}
