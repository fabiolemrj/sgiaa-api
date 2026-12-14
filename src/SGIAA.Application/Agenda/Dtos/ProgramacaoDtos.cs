using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda.Dtos;

public record CriarProgramacaoRequest(
    int CursoId,
    int ModuloId,
    int DisciplinaId,
    int TurmaId,
    int? InstrutorId,
    int? AmbienteId,
    DateOnly DataInicial,
    DateOnly DataFinal,
    List<DiaSemana> DiasSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFim);

public record AtualizarProgramacaoRequest(
    int? InstrutorId,
    int? AmbienteId,
    DateOnly DataInicial,
    DateOnly DataFinal,
    List<DiaSemana> DiasSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFim);

public record ProgramacaoResponse(
    int Id,
    int CursoId,
    int ModuloId,
    int DisciplinaId,
    int TurmaId,
    int? InstrutorId,
    int? AmbienteId,
    DateOnly DataInicial,
    DateOnly DataFinal,
    List<DiaSemana> DiasSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFim)
{
    public static ProgramacaoResponse De(Programacao programacao) => new(
        programacao.Id,
        programacao.CursoId,
        programacao.ModuloId,
        programacao.DisciplinaId,
        programacao.TurmaId,
        programacao.InstrutorId,
        programacao.AmbienteId,
        programacao.DataInicial,
        programacao.DataFinal,
        programacao.DiasSemana,
        programacao.HoraInicio,
        programacao.HoraFim);
}
