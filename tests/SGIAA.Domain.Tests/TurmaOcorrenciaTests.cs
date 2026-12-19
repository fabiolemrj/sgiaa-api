using SGIAA.Domain.Enums;
using SGIAA.Domain.Turmas;

namespace SGIAA.Domain.Tests;

public class TurmaOcorrenciaTests
{
    [Fact]
    public void Construtor_DescricaoVazia_DeveLancar()
    {
        Assert.ThrowsAny<ArgumentException>(() => new TurmaOcorrencia(
            1, TipoOcorrenciaTurma.Problema, new DateOnly(2026, 12, 10), "   "));
    }

    [Fact]
    public void Construtor_PontuacaoSemInstrutor_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new TurmaOcorrencia(
            1, TipoOcorrenciaTurma.PontuacaoInstrutor, new DateOnly(2026, 12, 10), "Avaliação", 8));
    }

    [Fact]
    public void Construtor_PontuacaoForaDoIntervalo_DeveLancar()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TurmaOcorrencia(
            1, TipoOcorrenciaTurma.PontuacaoInstrutor, new DateOnly(2026, 12, 10), "Avaliação", 11, 1));
    }

    [Fact]
    public void Construtor_PontuacaoEmTipoDiferente_DeveLancar()
    {
        Assert.Throws<ArgumentException>(() => new TurmaOcorrencia(
            1, TipoOcorrenciaTurma.Problema, new DateOnly(2026, 12, 10), "Problema", 5));
    }

    [Fact]
    public void Atualizar_PontuacaoValida_DeveArmazenarDados()
    {
        var ocorrencia = new TurmaOcorrencia(
            1, TipoOcorrenciaTurma.Problema, new DateOnly(2026, 12, 10), "  Problema  ");

        ocorrencia.Atualizar(
            TipoOcorrenciaTurma.PontuacaoInstrutor,
            new DateOnly(2026, 12, 12),
            "  Pontuação  ",
            9,
            3);

        Assert.Equal(TipoOcorrenciaTurma.PontuacaoInstrutor, ocorrencia.Tipo);
        Assert.Equal(new DateOnly(2026, 12, 12), ocorrencia.DataOcorrencia);
        Assert.Equal("Pontuação", ocorrencia.Descricao);
        Assert.Equal(9, ocorrencia.Pontuacao);
        Assert.Equal(3, ocorrencia.InstrutorId);
    }
}
