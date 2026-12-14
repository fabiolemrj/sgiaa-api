namespace SGIAA.Application.Agenda;

/// <summary>Calcula a distribuição da carga horária de uma disciplina em encontros.</summary>
public static class WorkloadCalculator
{
    /// <summary>
    /// Divide a carga horária (em horas) em durações de encontro (em minutos),
    /// permitindo um último encontro reduzido quando a carga não é divisível.
    /// </summary>
    public static IReadOnlyList<int> CalcularDuracaoEncontros(int cargaHorariaHoras, int duracaoMinutos)
    {
        if (cargaHorariaHoras <= 0)
        {
            throw new ArgumentException("A carga horária deve ser positiva.", nameof(cargaHorariaHoras));
        }

        return CalcularDuracaoEncontrosPorMinutos(cargaHorariaHoras * 60, duracaoMinutos);
    }

    /// <summary>Divide a carga horária (em minutos) em durações de encontro (em minutos).</summary>
    public static IReadOnlyList<int> CalcularDuracaoEncontrosPorMinutos(int cargaMinutos, int duracaoMinutos)
    {
        if (cargaMinutos <= 0)
        {
            throw new ArgumentException("A carga horária deve ser positiva.", nameof(cargaMinutos));
        }

        if (duracaoMinutos <= 0)
        {
            throw new ArgumentException("A duração deve ser positiva.", nameof(duracaoMinutos));
        }

        var completos = cargaMinutos / duracaoMinutos;
        var restante = cargaMinutos % duracaoMinutos;

        var duracoes = new List<int>(completos + 1);
        for (var i = 0; i < completos; i++)
        {
            duracoes.Add(duracaoMinutos);
        }

        if (restante > 0)
        {
            duracoes.Add(restante);
        }

        return duracoes;
    }

    /// <summary>Duração específica prevalece sobre a padrão; 0 quando nenhuma configurada.</summary>
    public static int ResolverDuracaoAplicavel(int? duracaoPadraoMinutos, int? duracaoEspecificaMinutos)
        => duracaoEspecificaMinutos ?? duracaoPadraoMinutos ?? 0;
}
