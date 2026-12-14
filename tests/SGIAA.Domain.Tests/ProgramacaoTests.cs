using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Tests;

public class ProgramacaoTests
{
    [Fact]
    public void Construtor_DataFinalAnteriorInicial_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new Programacao(
            1, 1, 1, 1, null, null,
            new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 10),
            [DiaSemana.Segunda], new TimeOnly(19, 0), new TimeOnly(22, 0)));
    }

    [Fact]
    public void Construtor_HoraFimIgualInicio_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new Programacao(
            1, 1, 1, 1, null, null,
            new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 20),
            [DiaSemana.Segunda], new TimeOnly(19, 0), new TimeOnly(19, 0)));
    }

    [Fact]
    public void Construtor_DiasSemanaDuplicados_DeveDistinguirEOrdenar()
    {
        var programacao = new Programacao(
            1, 1, 1, 1, null, null,
            new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 20),
            [DiaSemana.Quarta, DiaSemana.Segunda, DiaSemana.Segunda],
            new TimeOnly(19, 0), new TimeOnly(22, 0));

        Assert.Equal([DiaSemana.Segunda, DiaSemana.Quarta], programacao.DiasSemana);
    }
}
