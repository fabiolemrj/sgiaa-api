using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Comunicacao;
using SGIAA.Application.Comunicacao.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/emails")]
[PermissionAuthorize(Permissoes.EmailEnviar)]
public class EmailsController : ControllerBase
{
    private readonly IEmailService _emails;

    public EmailsController(IEmailService emails) => _emails = emails;

    [HttpGet]
    public async Task<IActionResult> ListarHistorico(
        [FromQuery] int? instrutorId,
        [FromQuery] int? programacaoId,
        CancellationToken ct)
        => Ok(await _emails.ListarHistoricoAsync(instrutorId, programacaoId, ct));

    [HttpPost("previa")]
    public async Task<IActionResult> Previa([FromBody] PreviaEmailRequest request, CancellationToken ct)
        => Ok(await _emails.GerarPreviaAsync(request, ct));

    [HttpPost("enviar")]
    public async Task<IActionResult> Enviar([FromBody] EnviarEmailRequest request, CancellationToken ct)
        => Ok(await _emails.EnviarAsync(request, ct));
}
