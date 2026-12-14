using SGIAA.Application.Agenda;

namespace SGIAA.Application.Tests;

public class WorkloadCalculatorTests
{
    [Fact]
    public void Calcular_CargaNaoDivisivel_DeveGerarUltimoReduzido()
    {
        var duracoes = WorkloadCalculator.CalcularDuracaoEncontros(31, 180);

        Assert.Equal(11, duracoes.Count);
        Assert.All(duracoes.Take(10), d => Assert.Equal(180, d));
        Assert.Equal(60, duracoes.Last());
    }

    [Fact]
    public void Calcular_CargaDivisivel_DeveGerarTodosIguais()
    {
        var duracoes = WorkloadCalculator.CalcularDuracaoEncontros(30, 180);

        Assert.Equal(10, duracoes.Count);
        Assert.All(duracoes, d => Assert.Equal(180, d));
    }

    [Fact]
    public void Calcular_CargaZero_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => WorkloadCalculator.CalcularDuracaoEncontros(0, 180));
    }

    [Fact]
    public void ResolverDuracao_EspecificaPrevaleceSobrePadrao()
    {
        Assert.Equal(90, WorkloadCalculator.ResolverDuracaoAplicavel(180, 90));
    }

    [Fact]
    public void CalcularPorMinutos_CargaRestante_DeveGerarEncontros()
    {
        var duracoes = WorkloadCalculator.CalcularDuracaoEncontrosPorMinutos(180, 60);

        Assert.Equal(3, duracoes.Count);
        Assert.All(duracoes, d => Assert.Equal(60, d));
    }
}
