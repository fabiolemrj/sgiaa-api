using SGIAA.Domain.Identity;

namespace SGIAA.Domain.Tests;

public class RefreshTokenTests
{
    [Fact]
    public void EstaAtivo_TokenNaoRevogadoENaoExpirado_DeveSerVerdadeiro()
    {
        var token = new RefreshToken(1, "abc", DateTime.UtcNow.AddDays(1));
        Assert.True(token.EstaAtivo());
    }

    [Fact]
    public void Revogar_TornaTokenInativo()
    {
        var token = new RefreshToken(1, "abc", DateTime.UtcNow.AddDays(1));

        token.Revogar();

        Assert.False(token.EstaAtivo());
    }

    [Fact]
    public void EstaAtivo_TokenExpirado_DeveSerFalso()
    {
        var token = new RefreshToken(1, "abc", DateTime.UtcNow.AddMinutes(-1));
        Assert.False(token.EstaAtivo());
    }
}
