using SGIAA.Domain.Academico;

namespace SGIAA.Domain.Tests;

public class DisciplinaSequenciaTests
{
    [Fact]
    public void Construtor_OrdemZero_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new DisciplinaSequencia(1, 2, 0));
    }

    [Fact]
    public void Construtor_OrdemNegativa_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new DisciplinaSequencia(1, 2, -1));
    }

    [Fact]
    public void Construtor_OrdemValida_DeveCriar()
    {
        var sequencia = new DisciplinaSequencia(1, 2, 3);

        Assert.Equal(1, sequencia.CursoId);
        Assert.Equal(2, sequencia.DisciplinaId);
        Assert.Equal(3, sequencia.Ordem);
    }

    [Fact]
    public void AlterarOrdem_OrdemInvalida_DeveLancar()
    {
        var sequencia = new DisciplinaSequencia(1, 2, 1);

        Assert.Throws<ArgumentException>(() => sequencia.AlterarOrdem(0));
    }

    [Fact]
    public void AlterarOrdem_OrdemValida_DeveAtualizar()
    {
        var sequencia = new DisciplinaSequencia(1, 2, 1);

        sequencia.AlterarOrdem(5);

        Assert.Equal(5, sequencia.Ordem);
    }
}
