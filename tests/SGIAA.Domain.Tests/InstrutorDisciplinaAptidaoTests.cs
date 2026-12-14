using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Domain.Tests;

public class InstrutorDisciplinaAptidaoTests
{
    [Fact]
    public void Construtor_StatusInicialDeveSerPendente()
    {
        var aptidao = new InstrutorDisciplinaAptidao(1, 2);

        Assert.Equal(StatusAptidao.Pendente, aptidao.Status);
    }

    [Fact]
    public void Avaliar_DeveAlterarStatus()
    {
        var aptidao = new InstrutorDisciplinaAptidao(1, 2);

        aptidao.Avaliar(StatusAptidao.Apto);

        Assert.Equal(StatusAptidao.Apto, aptidao.Status);
    }
}
