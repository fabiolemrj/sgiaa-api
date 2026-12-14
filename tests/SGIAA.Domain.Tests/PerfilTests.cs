using SGIAA.Domain.Identity;

namespace SGIAA.Domain.Tests;

public class PerfilTests
{
    [Fact]
    public void Construtor_DeveNormalizarNome()
    {
        var perfil = new Perfil("  Coordenação  ", "Descrição");

        Assert.Equal("Coordenação", perfil.Nome);
        Assert.Equal("Descrição", perfil.Descricao);
    }

    [Fact]
    public void Construtor_ComNomeVazio_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new Perfil(" "));
    }

    [Fact]
    public void Atualizar_DeveAtualizarNomeEDescricao()
    {
        var perfil = new Perfil("Antigo");

        perfil.Atualizar("  Novo  ", "Nova descrição");

        Assert.Equal("Novo", perfil.Nome);
        Assert.Equal("Nova descrição", perfil.Descricao);
    }
}
