namespace SGIAA.Domain.Agenda;

/// <summary>
/// Intervalo de tempo semiaberto [Inicio, Fim).
/// Dois intervalos em que o primeiro termina exatamente quando o segundo começa não se sobrepõem.
/// </summary>
public readonly record struct IntervaloTempo(DateTime Inicio, DateTime Fim)
{
    public static IntervaloTempo De(DateOnly data, TimeOnly inicio, TimeOnly fim)
        => new(data.ToDateTime(inicio), data.ToDateTime(fim));

    public bool Sobrepoe(IntervaloTempo outro) => Inicio < outro.Fim && outro.Inicio < Fim;
}
