using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorCursoRequest(
    string Nome,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record AtualizarInstrutorCursoRequest(
    string Nome,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record InstrutorCursoResponse(
    int Id,
    int InstrutorId,
    string Nome,
    string? Instituicao,
    int? CargaHoraria,
    DateOnly? DataConclusao,
    string? Descricao)
{
    public static InstrutorCursoResponse De(InstrutorCurso curso) => new(
        curso.Id,
        curso.InstrutorId,
        curso.Nome,
        curso.Instituicao,
        curso.CargaHoraria,
        curso.DataConclusao,
        curso.Descricao);
}
