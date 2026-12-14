using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SGIAA.Api.Authorization;

namespace SGIAA.Api.Tests;

public class PermissionAuthorizationHandlerTests
{
    private readonly PermissionAuthorizationHandler _handler = new();

    private static AuthorizationHandlerContext CriarContexto(IEnumerable<string> permissoes, string required)
    {
        var identity = new ClaimsIdentity(permissoes.Select(p => new Claim("permissao", p)));
        var principal = new ClaimsPrincipal(identity);

        return new AuthorizationHandlerContext(
            [new PermissionRequirement(required)],
            principal,
            resource: null);
    }

    [Fact]
    public async Task Handle_PermissaoPresente_DeveSuceder()
    {
        var contexto = CriarContexto(["PERM1", "PERM2"], "PERM2");

        await _handler.HandleAsync(contexto);

        Assert.True(contexto.HasSucceeded);
    }

    [Fact]
    public async Task Handle_PermissaoAusente_NaoDeveSuceder()
    {
        var contexto = CriarContexto(["PERM1"], "PERM2");

        await _handler.HandleAsync(contexto);

        Assert.False(contexto.HasSucceeded);
    }

    [Fact]
    public async Task Handle_ComparacaoIgnoraCaixa()
    {
        var contexto = CriarContexto(["perm2"], "PERM2");

        await _handler.HandleAsync(contexto);

        Assert.True(contexto.HasSucceeded);
    }
}
