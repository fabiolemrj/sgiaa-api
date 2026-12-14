using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorDisponibilidadeRequest(
    DiaSemana DiaSemana,
    PeriodoDia PeriodoDia,
    TimeOnly HoraInicio,
    TimeOnly HoraFim);

public record AtualizarInstrutorDisponibilidadeRequest(
    DiaSemana DiaSemana,
    PeriodoDia PeriodoDia,
    TimeOnly HoraInicio,
    TimeOnly HoraFim);

public record InstrutorDisponibilidadeResponse(
    int Id,
    int InstrutorId,
    DiaSemana DiaSemana,
    PeriodoDia PeriodoDia,
    TimeOnly HoraInicio,
    TimeOnly HoraFim)
{
    public static InstrutorDisponibilidadeResponse De(InstrutorDisponibilidade disponibilidade) => new(
        disponibilidade.Id,
        disponibilidade.InstrutorId,
        disponibilidade.DiaSemana,
        disponibilidade.PeriodoDia,
        disponibilidade.HoraInicio,
        disponibilidade.HoraFim);
}
