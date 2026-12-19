using SGIAA.Domain.Enums;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Turmas.Dtos;

public record CriarTurmaOcorrenciaRequest(
    TipoOcorrenciaTurma Tipo,
    DateOnly DataOcorrencia,
    string Descricao,
    int? Pontuacao = null,
    int? InstrutorId = null);

public record AtualizarTurmaOcorrenciaRequest(
    TipoOcorrenciaTurma Tipo,
    DateOnly DataOcorrencia,
    string Descricao,
    int? Pontuacao = null,
    int? InstrutorId = null);

public record TurmaOcorrenciaResponse(
    int Id,
    int TurmaId,
    TipoOcorrenciaTurma Tipo,
    DateOnly DataOcorrencia,
    string Descricao,
    int? Pontuacao,
    int? InstrutorId,
    string? InstrutorNome)
{
    public static TurmaOcorrenciaResponse De(TurmaOcorrencia ocorrencia, string? instrutorNome = null) => new(
        ocorrencia.Id,
        ocorrencia.TurmaId,
        ocorrencia.Tipo,
        ocorrencia.DataOcorrencia,
        ocorrencia.Descricao,
        ocorrencia.Pontuacao,
        ocorrencia.InstrutorId,
        instrutorNome);
}
