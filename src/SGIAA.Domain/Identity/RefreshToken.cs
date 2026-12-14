using SGIAA.Domain.Common;

namespace SGIAA.Domain.Identity;

/// <summary>Token de atualização de sessão (ADR-002).</summary>
public class RefreshToken : BaseEntity
{
    public int UsuarioId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public DateTime Expiracao { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? RevogadoEm { get; private set; }

    public Usuario Usuario { get; private set; } = null!;

    private RefreshToken() { }

    public RefreshToken(int usuarioId, string token, DateTime expiracao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        UsuarioId = usuarioId;
        Token = token;
        Expiracao = expiracao;
        CriadoEm = DateTime.UtcNow;
    }

    public void Revogar() => RevogadoEm = DateTime.UtcNow;

    public bool EstaAtivo() => RevogadoEm is null && Expiracao > DateTime.UtcNow;
}
