using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using SGIAA.Application.Options;
using SGIAA.Infrastructure.Identity;

namespace SGIAA.Infrastructure.Tests;

public class TokenServiceTests
{
    private readonly TokenService _service = new(Options.Create(new JwtOptions
    {
        Issuer = "SGIAA",
        Audience = "SGIAA",
        SigningKey = "chave-de-teste-com-tamanho-suficiente-123456",
        AccessTokenMinutes = 60,
        RefreshTokenDays = 14
    }));

    [Fact]
    public void GerarAccessToken_DeveConterClaims()
    {
        var token = _service.GerarAccessToken(42, "João", "joao@teste.com", new[] { "PERM1", "PERM2" });

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("42", jwt.Subject);
        Assert.Contains(jwt.Claims, c => c.Type == "permissao" && c.Value == "PERM1");
        Assert.Contains(jwt.Claims, c => c.Type == "permissao" && c.Value == "PERM2");
    }

    [Fact]
    public void GerarRefreshToken_DeveSerUnicoENaoVazio()
    {
        var t1 = _service.GerarRefreshToken();
        var t2 = _service.GerarRefreshToken();

        Assert.NotEmpty(t1);
        Assert.NotEqual(t1, t2);
    }
}
