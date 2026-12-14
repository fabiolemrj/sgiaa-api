using SGIAA.Domain.Identity;

namespace SGIAA.Domain.Tests;

public class UsuarioTests
{
    [Fact]
    public void Construtor_DeveNormalizarNomeEEmail()
    {
        var usuario = new Usuario("  João Silva  ", "  JOÃO@Exemplo.com  ", "hash");

        Assert.Equal("João Silva", usuario.Nome);
        Assert.Equal("joão@exemplo.com", usuario.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_ComNomeVazio_DeveLancar(string nome)
    {
        Assert.Throws<ArgumentException>(() => new Usuario(nome, "a@b.com", "hash"));
    }

    [Fact]
    public void Construtor_ComEmailVazio_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new Usuario("Nome", " ", "hash"));
    }

    [Fact]
    public void InativarEAtivar_DeveAlternarAtivo()
    {
        var usuario = new Usuario("Nome", "a@b.com", "hash");

        usuario.Inativar();
        Assert.False(usuario.Ativo);

        usuario.Ativar();
        Assert.True(usuario.Ativo);
    }

    [Fact]
    public void Atualizar_DeveNormalizarNomeEEmail()
    {
        var usuario = new Usuario("Nome", "a@b.com", "hash");

        usuario.Atualizar("  Novo Nome  ", "  NOVO@Exemplo.com  ");

        Assert.Equal("Novo Nome", usuario.Nome);
        Assert.Equal("novo@exemplo.com", usuario.Email);
    }
}
