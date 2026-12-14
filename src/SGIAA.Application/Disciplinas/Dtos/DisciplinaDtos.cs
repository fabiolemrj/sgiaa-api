using SGIAA.Domain.Academico;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Disciplinas.Dtos;

public record CriarDisciplinaRequest(
    int ModuloId,
    string Nome,
    int CargaHoraria,
    string? Descricao = null,
    int? DuracaoPadraoMinutos = null,
    int? DuracaoEspecificaMinutos = null);

public record AtualizarDisciplinaRequest(
    string Nome,
    int CargaHoraria,
    string? Descricao = null,
    int? DuracaoPadraoMinutos = null,
    int? DuracaoEspecificaMinutos = null);

public record DisciplinaResponse(
    int Id,
    int ModuloId,
    string Nome,
    string? Descricao,
    int CargaHoraria,
    StatusAtivo Situacao,
    int? DuracaoPadraoMinutos,
    int? DuracaoEspecificaMinutos)
{
    public static DisciplinaResponse De(Disciplina disciplina) => new(
        disciplina.Id,
        disciplina.ModuloId,
        disciplina.Nome,
        disciplina.Descricao,
        disciplina.CargaHoraria,
        disciplina.Situacao,
        disciplina.DuracaoPadraoMinutos,
        disciplina.DuracaoEspecificaMinutos);
}
