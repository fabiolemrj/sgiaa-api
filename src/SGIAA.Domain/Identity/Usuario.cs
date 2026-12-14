using SGIAA.Domain.Common;

namespace SGIAA.Domain.Identity;

public class Usuario : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool Ativo { get; private set; } = true;

    /// <summary>Preparação futura para login externo (ADR-004).</summary>
    public string? ProvedorExterno { get; private set; }
    public string? IdentificadorExterno { get; private set; }

    public ICollection<UsuarioPerfil> Perfis { get; private set; } = new List<UsuarioPerfil>();
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

    private Usuario() { }

    public Usuario(string nome, string email, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
    }

    public void AtualizarSenha(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        PasswordHash = passwordHash;
    }

    public void Atualizar(string nome, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
    }

    public void Ativar() => Ativo = true;
    public void Inativar() => Ativo = false;
}
