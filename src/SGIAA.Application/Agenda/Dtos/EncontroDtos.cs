using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda.Dtos;

public record CriarEncontroRequest(
    int ProgramacaoId,
    DateOnly Data,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    int DuracaoMinutos,
    int? InstrutorId = null,
    int? AmbienteId = null);

public record AtualizarEncontroRequest(
    DateOnly Data,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    int? InstrutorId = null,
    int? AmbienteId = null);

public record AlterarSituacaoRequest(SituacaoEncontro Situacao);

public record EncontroResponse(
    int Id,
    int ProgramacaoId,
    DateOnly Data,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    int DuracaoMinutos,
    int? InstrutorId,
    int? AmbienteId,
    SituacaoEncontro Situacao,
    bool Fixo = false)
{
    public static EncontroResponse De(Encontro encontro) => new(
        encontro.Id,
        encontro.ProgramacaoId,
        encontro.Data,
        encontro.HoraInicio,
        encontro.HoraFim,
        encontro.DuracaoMinutos,
        encontro.InstrutorId,
        encontro.AmbienteId,
        encontro.Situacao,
        encontro.Fixo);
}

public record EncontroHistoricoResponse(
    int Id,
    int EncontroId,
    DateTime DataHoraUtc,
    string Descricao,
    OrigemOperacao Origem,
    int? UsuarioId)
{
    public static EncontroHistoricoResponse De(EncontroHistorico historico) => new(
        historico.Id,
        historico.EncontroId,
        historico.DataHoraUtc,
        historico.Descricao,
        historico.Origem,
        historico.UsuarioId);
}
