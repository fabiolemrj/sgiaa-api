namespace SGIAA.Domain.Common;

/// <summary>Chave de idempotência já processada, usada para impedir execução duplicada de operações.</summary>
public class RequisicaoIdempotente : BaseEntity
{
    public string Chave { get; private set; } = string.Empty;
    public string Endpoint { get; private set; } = string.Empty;
    public DateTime CriadoEmUtc { get; private set; }

    private RequisicaoIdempotente() { }

    public RequisicaoIdempotente(string chave, string endpoint)
    {
        if (string.IsNullOrWhiteSpace(chave))
        {
            throw new ArgumentException("A chave de idempotência é obrigatória.", nameof(chave));
        }

        Chave = chave.Trim();
        Endpoint = endpoint;
        CriadoEmUtc = DateTime.UtcNow;
    }
}
