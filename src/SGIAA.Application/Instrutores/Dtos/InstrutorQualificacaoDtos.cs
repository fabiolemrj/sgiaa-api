using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorQualificacaoRequest(
    string Nome,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record AtualizarInstrutorQualificacaoRequest(
    string Nome,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record InstrutorQualificacaoResponse(
    int Id,
    int InstrutorId,
    string Nome,
    string? Instituicao,
    int? CargaHoraria,
    DateOnly? DataConclusao,
    string? Descricao)
{
    public static InstrutorQualificacaoResponse De(InstrutorQualificacao qualificacao) => new(
        qualificacao.Id,
        qualificacao.InstrutorId,
        qualificacao.Nome,
        qualificacao.Instituicao,
        qualificacao.CargaHoraria,
        qualificacao.DataConclusao,
        qualificacao.Descricao);
}
