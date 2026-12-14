using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorFormacaoRequest(
    string Titulo,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record AtualizarInstrutorFormacaoRequest(
    string Titulo,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record InstrutorFormacaoResponse(
    int Id,
    int InstrutorId,
    string Titulo,
    string? Instituicao,
    int? CargaHoraria,
    DateOnly? DataConclusao,
    string? Descricao)
{
    public static InstrutorFormacaoResponse De(InstrutorFormacao formacao) => new(
        formacao.Id,
        formacao.InstrutorId,
        formacao.Titulo,
        formacao.Instituicao,
        formacao.CargaHoraria,
        formacao.DataConclusao,
        formacao.Descricao);
}
