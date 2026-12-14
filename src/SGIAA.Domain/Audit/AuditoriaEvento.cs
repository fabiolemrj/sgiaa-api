using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Audit;

/// <summary>Evento de auditoria de negócio (Func. §19 / Espec. Técnica §19).</summary>
public class AuditoriaEvento : BaseEntity
{
    public int? UsuarioId { get; private set; }
    public DateTime DataHoraUtc { get; private set; }
    public string Modulo { get; private set; } = string.Empty;
    public string Operacao { get; private set; } = string.Empty;
    public string? Entidade { get; private set; }
    public string? RegistroId { get; private set; }
    public string? ValoresAnteriores { get; private set; }
    public string? ValoresNovos { get; private set; }
    public string? Resultado { get; private set; }
    public OrigemOperacao Origem { get; private set; }
    public string? CorrelacaoId { get; private set; }

    private AuditoriaEvento() { }

    public AuditoriaEvento(
        string modulo,
        string operacao,
        OrigemOperacao origem,
        int? usuarioId = null,
        string? entidade = null,
        string? registroId = null,
        string? valoresAnteriores = null,
        string? valoresNovos = null,
        string? resultado = null,
        string? correlacaoId = null)
    {
        DataHoraUtc = DateTime.UtcNow;
        Modulo = modulo;
        Operacao = operacao;
        Origem = origem;
        UsuarioId = usuarioId;
        Entidade = entidade;
        RegistroId = registroId;
        ValoresAnteriores = valoresAnteriores;
        ValoresNovos = valoresNovos;
        Resultado = resultado;
        CorrelacaoId = correlacaoId;
    }
}
