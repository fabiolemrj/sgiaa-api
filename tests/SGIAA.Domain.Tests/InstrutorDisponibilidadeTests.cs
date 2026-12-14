using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Domain.Tests;

public class InstrutorDisponibilidadeTests
{
    [Fact]
    public void Construtor_HoraFimIgualHoraInicio_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() =>
            new InstrutorDisponibilidade(1, DiaSemana.Segunda, PeriodoDia.Manha,
                new TimeOnly(8, 0), new TimeOnly(8, 0)));
    }

    [Fact]
    public void Construtor_HoraFimAnteriorHoraInicio_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() =>
            new InstrutorDisponibilidade(1, DiaSemana.Segunda, PeriodoDia.Manha,
                new TimeOnly(12, 0), new TimeOnly(8, 0)));
    }

    [Fact]
    public void Construtor_IntervaloValido_DeveCriar()
    {
        var disponibilidade = new InstrutorDisponibilidade(1, DiaSemana.Sexta, PeriodoDia.Noite,
            new TimeOnly(19, 0), new TimeOnly(22, 0));

        Assert.Equal(DiaSemana.Sexta, disponibilidade.DiaSemana);
        Assert.Equal(new TimeOnly(19, 0), disponibilidade.HoraInicio);
        Assert.Equal(new TimeOnly(22, 0), disponibilidade.HoraFim);
    }
}
