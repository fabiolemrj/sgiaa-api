using SGIAA.Domain.Audit;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Contracts.Audit;

/// <summary>Filtros da consulta de auditoria (Func. §19 / Espec. Técnica §19).</summary>
public record AuditoriaFiltro(
    string? Modulo = null,
    string? Operacao = null,
    int? UsuarioId = null,
    string? Entidade = null,
    string? RegistroId = null,
    string? Resultado = null,
    OrigemOperacao? Origem = null,
    DateTime? DataInicioUtc = null,
    DateTime? DataFimUtc = null);

public interface IAuditoriaConsultaRepository
{
    Task<(IReadOnlyList<AuditoriaEvento> Itens, int TotalItens)> ListarAsync(
        AuditoriaFiltro filtro,
        int pagina,
        int tamanhoPagina,
        CancellationToken ct = default);
}
