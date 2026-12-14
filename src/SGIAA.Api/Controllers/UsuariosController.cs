using Microsoft.AspNetCore.Mvc;
using SGIAA.Api.Authorization;
using SGIAA.Application.Identity;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Authorization;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/usuarios")]
[PermissionAuthorize(Permissoes.UsuariosAdministrar)]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarios;

    public UsuariosController(IUsuarioService usuarios) => _usuarios = usuarios;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => Ok(await _usuarios.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
        => (await _usuarios.ObterPorIdAsync(id, ct)) is { } usuario ? Ok(usuario) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarUsuarioRequest request, CancellationToken ct)
    {
        var usuario = await _usuarios.CriarAsync(request, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, usuario);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarUsuarioRequest request, CancellationToken ct)
    {
        await _usuarios.AtualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/senha")]
    public async Task<IActionResult> TrocarSenha(int id, [FromBody] TrocarSenhaRequest request, CancellationToken ct)
    {
        await _usuarios.TrocarSenhaAsync(id, request, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/ativar")]
    public async Task<IActionResult> Ativar(int id, CancellationToken ct)
    {
        await _usuarios.AtivarAsync(id, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id, CancellationToken ct)
    {
        await _usuarios.InativarAsync(id, ct);
        return NoContent();
    }
}
