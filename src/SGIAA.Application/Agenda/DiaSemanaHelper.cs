using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

/// <summary>Conversão de data para dia da semana do domínio.</summary>
public static class DiaSemanaHelper
{
    public static DiaSemana De(DateOnly data) => data.DayOfWeek switch
    {
        DayOfWeek.Monday => DiaSemana.Segunda,
        DayOfWeek.Tuesday => DiaSemana.Terca,
        DayOfWeek.Wednesday => DiaSemana.Quarta,
        DayOfWeek.Thursday => DiaSemana.Quinta,
        DayOfWeek.Friday => DiaSemana.Sexta,
        DayOfWeek.Saturday => DiaSemana.Sabado,
        DayOfWeek.Sunday => DiaSemana.Domingo,
        _ => throw new ArgumentOutOfRangeException(nameof(data))
    };
}
