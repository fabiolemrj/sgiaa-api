using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda.Dtos;

public record AgendaItemResponse(
    int EncontroId,
    int ProgramacaoId,
    DateOnly Data,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    int DuracaoMinutos,
    SituacaoEncontro Situacao,
    string? CursoNome,
    string? DisciplinaNome,
    string? TurmaCodigo,
    string? InstrutorNome,
    string? AmbienteNome);
