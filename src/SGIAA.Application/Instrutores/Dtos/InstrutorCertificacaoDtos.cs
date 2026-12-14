using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorCertificacaoRequest(
    string Nome,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record AtualizarInstrutorCertificacaoRequest(
    string Nome,
    string? Instituicao = null,
    int? CargaHoraria = null,
    DateOnly? DataConclusao = null,
    string? Descricao = null);

public record InstrutorCertificacaoResponse(
    int Id,
    int InstrutorId,
    string Nome,
    string? Instituicao,
    int? CargaHoraria,
    DateOnly? DataConclusao,
    string? Descricao)
{
    public static InstrutorCertificacaoResponse De(InstrutorCertificacao certificacao) => new(
        certificacao.Id,
        certificacao.InstrutorId,
        certificacao.Nome,
        certificacao.Instituicao,
        certificacao.CargaHoraria,
        certificacao.DataConclusao,
        certificacao.Descricao);
}
