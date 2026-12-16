using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Auditoria;
using SGIAA.Application.Auditoria.Dtos;
using SGIAA.Domain.Authorization;
using SGIAA.Domain.Enums;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/auditoria")]
[PermissionAuthorize(Permissoes.AuditoriaConsultar)]
public class AuditoriaController : ControllerBase
{
    private readonly IAuditoriaConsultaService _auditoria;

    public AuditoriaController(IAuditoriaConsultaService auditoria) => _auditoria = auditoria;

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] string? modulo,
        [FromQuery] string? operacao,
        [FromQuery] int? usuarioId,
        [FromQuery] string? entidade,
        [FromQuery] string? registroId,
        [FromQuery] string? resultado,
        [FromQuery] OrigemOperacao? origem,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        CancellationToken ct = default)
    {
        var request = new ConsultarAuditoriaRequest(
            modulo,
            operacao,
            usuarioId,
            entidade,
            registroId,
            resultado,
            origem,
            dataInicio,
            dataFim,
            pagina,
            tamanhoPagina);

        return Ok(await _auditoria.ListarAsync(request, ct));
    }
}
