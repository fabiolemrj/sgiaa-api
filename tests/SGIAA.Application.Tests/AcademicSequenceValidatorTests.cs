using SGIAA.Application.Agenda;
using SGIAA.Domain.Academico;

namespace SGIAA.Application.Tests;

public class AcademicSequenceValidatorTests
{
    [Fact]
    public void Validar_OrdemRespeitada_NaoRetornaErros()
    {
        var sequencias = new List<DisciplinaSequencia>
        {
            new(1, 10, 1),
            new(1, 20, 2),
        };

        var erros = AcademicSequenceValidator.Validar([10, 20], sequencias);

        Assert.Empty(erros);
    }

    [Fact]
    public void Validar_OrdemViolada_RetornaErro()
    {
        var sequencias = new List<DisciplinaSequencia>
        {
            new(1, 10, 1),
            new(1, 20, 2),
        };

        var erros = AcademicSequenceValidator.Validar([20, 10], sequencias);

        Assert.Single(erros);
    }

    [Fact]
    public void Validar_DisciplinaForaDaOrdem_Ignorada()
    {
        var sequencias = new List<DisciplinaSequencia>
        {
            new(1, 10, 1),
            new(1, 20, 2),
        };

        var erros = AcademicSequenceValidator.Validar([10], sequencias);

        Assert.Empty(erros);
    }
}
