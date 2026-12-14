using SGIAA.Domain.Enums;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Turmas.Dtos;

public record CriarTurmaRequest(
    string Codigo,
    int CursoId,
    DateOnly DataInicio,
    DateOnly DataFim,
    int QuantidadeAlunos,
    int? PeriodoLetivoId = null);

public record AtualizarTurmaRequest(
    string Codigo,
    DateOnly DataInicio,
    DateOnly DataFim,
    int QuantidadeAlunos,
    int? PeriodoLetivoId = null);

public record TurmaResponse(
    int Id,
    string Codigo,
    int CursoId,
    int? PeriodoLetivoId,
    DateOnly DataInicio,
    DateOnly DataFim,
    int QuantidadeAlunos,
    SituacaoTurma Situacao)
{
    public static TurmaResponse De(Turma turma) => new(
        turma.Id,
        turma.Codigo,
        turma.CursoId,
        turma.PeriodoLetivoId,
        turma.DataInicio,
        turma.DataFim,
        turma.QuantidadeAlunos,
        turma.Situacao);
}
