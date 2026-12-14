using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGIAA.Application.Agenda;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/agenda")]
[Authorize]
public class AgendaController : ControllerBase
{
    private readonly IAgendaService _agenda;

    public AgendaController(IAgendaService agenda) => _agenda = agenda;

    [HttpGet]
    public async Task<IActionResult> Consultar(
        [FromQuery] DateOnly? dataInicio,
        [FromQuery] DateOnly? dataFim,
        [FromQuery] int? cursoId,
        [FromQuery] int? disciplinaId,
        [FromQuery] int? instrutorId,
        [FromQuery] int? turmaId,
        CancellationToken ct)
        => Ok(await _agenda.ConsultarAsync(dataInicio, dataFim, cursoId, disciplinaId, instrutorId, turmaId, ct));
}
