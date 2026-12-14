using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Agenda;

/// <summary>Registro de alteração de um encontro (histórico imutável).</summary>
public class EncontroHistorico : BaseEntity
{
    public int EncontroId { get; private set; }
    public DateTime DataHoraUtc { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public OrigemOperacao Origem { get; private set; }
    public int? UsuarioId { get; private set; }

    public Encontro Encontro { get; private set; } = null!;

    private EncontroHistorico() { }

    public EncontroHistorico(int encontroId, string descricao, OrigemOperacao origem, int? usuarioId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(descricao);

        EncontroId = encontroId;
        DataHoraUtc = DateTime.UtcNow;
        Descricao = descricao.Trim();
        Origem = origem;
        UsuarioId = usuarioId;
    }
}
