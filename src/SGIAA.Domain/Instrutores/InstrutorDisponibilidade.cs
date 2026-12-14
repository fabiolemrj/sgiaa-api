using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Instrutores;

public class InstrutorDisponibilidade : BaseEntity
{
    public int InstrutorId { get; private set; }
    public DiaSemana DiaSemana { get; private set; }
    public PeriodoDia PeriodoDia { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public TimeOnly HoraFim { get; private set; }

    public Instrutor Instrutor { get; private set; } = null!;

    private InstrutorDisponibilidade() { }

    public InstrutorDisponibilidade(
        int instrutorId,
        DiaSemana diaSemana,
        PeriodoDia periodoDia,
        TimeOnly horaInicio,
        TimeOnly horaFim)
    {
        if (horaFim <= horaInicio)
        {
            throw new ArgumentException("A hora final deve ser posterior à hora inicial.");
        }

        InstrutorId = instrutorId;
        DiaSemana = diaSemana;
        PeriodoDia = periodoDia;
        HoraInicio = horaInicio;
        HoraFim = horaFim;
    }

    public void Atualizar(
        DiaSemana diaSemana,
        PeriodoDia periodoDia,
        TimeOnly horaInicio,
        TimeOnly horaFim)
    {
        if (horaFim <= horaInicio)
        {
            throw new ArgumentException("A hora final deve ser posterior à hora inicial.");
        }

        DiaSemana = diaSemana;
        PeriodoDia = periodoDia;
        HoraInicio = horaInicio;
        HoraFim = horaFim;
    }
}
