using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorExperienciaRequest(
    string Titulo,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record AtualizarInstrutorExperienciaRequest(
    string Titulo,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record InstrutorExperienciaResponse(
    int Id,
    int InstrutorId,
    string Titulo,
    string? Instituicao,
    int? CargaHoraria,
    DateOnly? DataConclusao,
    string? Descricao)
{
    public static InstrutorExperienciaResponse De(InstrutorExperiencia experiencia) => new(
        experiencia.Id,
        experiencia.InstrutorId,
        experiencia.Titulo,
        experiencia.Instituicao,
        experiencia.CargaHoraria,
        experiencia.DataConclusao,
        experiencia.Descricao);
}
