using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Identity;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/perfis")]
[PermissionAuthorize(Permissoes.UsuariosAdministrar)]
public class PerfisController : ControllerBase
{
    private readonly IPerfilService _perfis;

    public PerfisController(IPerfilService perfis) => _perfis = perfis;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _perfis.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _perfis.ObterPorIdAsync(id, ct)) is { } perfil ? Ok(perfil) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPerfilRequest request, CancellationToken ct)
    {
        var perfil = await _perfis.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = perfil.Id }, perfil);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarPerfilRequest request, CancellationToken ct)
    {
        await _perfis.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await _perfis.RemoverAsync(id, ct);
        return NoContent();
    }
}
