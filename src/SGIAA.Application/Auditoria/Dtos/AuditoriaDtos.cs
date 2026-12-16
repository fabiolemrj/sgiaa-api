using SGIAA.Domain.Audit;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Auditoria.Dtos;

public record ConsultarAuditoriaRequest(
    string? Modulo = null,
    string? Operacao = null,
    int? UsuarioId = null,
    string? Entidade = null,
    string? RegistroId = null,
    string? Resultado = null,
    OrigemOperacao? Origem = null,
    DateTime? DataInicio = null,
    DateTime? DataFim = null,
    int Pagina = 1,
    int TamanhoPagina = 20);

public record AuditoriaEventoResponse(
    int Id,
    int? UsuarioId,
    DateTime DataHoraUtc,
    string Modulo,
    string Operacao,
    string? Entidade,
    string? RegistroId,
    string? ValoresAnteriores,
    string? ValoresNovos,
    string? Resultado,
    OrigemOperacao Origem,
    string? CorrelacaoId)
{
    public static AuditoriaEventoResponse De(AuditoriaEvento evento) => new(
        evento.Id,
        evento.UsuarioId,
        evento.DataHoraUtc,
        evento.Modulo,
        evento.Operacao,
        evento.Entidade,
        evento.RegistroId,
        evento.ValoresAnteriores,
        evento.ValoresNovos,
        evento.Resultado,
        evento.Origem,
        evento.CorrelacaoId);
}
