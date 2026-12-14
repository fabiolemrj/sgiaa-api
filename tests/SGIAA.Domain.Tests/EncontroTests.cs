using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Tests;

public class EncontroTests
{
    [Fact]
    public void Construtor_DeveIniciarProgramada()
    {
        var encontro = new Encontro(1, new DateOnly(2026, 12, 14),
            new TimeOnly(19, 0), new TimeOnly(22, 0), 180);

        Assert.Equal(SituacaoEncontro.Programada, encontro.Situacao);
        Assert.Equal(180, encontro.DuracaoMinutos);
    }

    [Fact]
    public void Construtor_DuracaoZero_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new Encontro(1,
            new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(22, 0), 0));
    }

    [Fact]
    public void Construtor_HoraFimAnteriorInicio_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new Encontro(1,
            new DateOnly(2026, 12, 14), new TimeOnly(22, 0), new TimeOnly(19, 0), 180));
    }

    [Fact]
    public void MarcarCancelada_DeveAlterarSituacao()
    {
        var encontro = new Encontro(1, new DateOnly(2026, 12, 14),
            new TimeOnly(19, 0), new TimeOnly(22, 0), 180);

        encontro.MarcarCancelada();

        Assert.Equal(SituacaoEncontro.Cancelada, encontro.Situacao);
    }

    [Fact]
    public void RegistrarHistorico_DeveAdicionarEntrada()
    {
        var encontro = new Encontro(1, new DateOnly(2026, 12, 14),
            new TimeOnly(19, 0), new TimeOnly(22, 0), 180);

        encontro.RegistrarHistorico("Alteração de horário", OrigemOperacao.Web, 7);

        Assert.Single(encontro.Historico);
        Assert.Equal(OrigemOperacao.Web, encontro.Historico.First().Origem);
        Assert.Equal(7, encontro.Historico.First().UsuarioId);
    }
}
