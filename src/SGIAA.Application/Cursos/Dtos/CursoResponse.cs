using SGIAA.Domain.Academico;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Cursos.Dtos;

public record CursoResponse(
    int Id,
    string Nome,
    string? Descricao,
    int CargaHorariaTotal,
    StatusAtivo Situacao)
{
    public static CursoResponse De(Curso curso) => new(
        curso.Id,
        curso.Nome,
        curso.Descricao,
        curso.CargaHorariaTotal,
        curso.Situacao);
}
