using SGIAA.Infrastructure.Identity;

namespace SGIAA.Infrastructure.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Hash_DeveProduzirValorDiferenteDaSenha()
    {
        var hash = _hasher.Hash("senha-secreta");

        Assert.NotEqual("senha-secreta", hash);
        Assert.Contains('.', hash);
    }

    [Fact]
    public void Hash_DeveGerarSaltDiferente()
    {
        var h1 = _hasher.Hash("mesma-senha");
        var h2 = _hasher.Hash("mesma-senha");

        Assert.NotEqual(h1, h2);
    }

    [Fact]
    public void Verificar_SenhaCorreta_RetornaTrue()
    {
        var hash = _hasher.Hash("senha");

        Assert.True(_hasher.Verificar("senha", hash));
    }

    [Fact]
    public void Verificar_SenhaIncorreta_RetornaFalse()
    {
        var hash = _hasher.Hash("senha");

        Assert.False(_hasher.Verificar("outra", hash));
    }
}
