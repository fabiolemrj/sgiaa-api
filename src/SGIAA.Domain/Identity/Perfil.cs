using SGIAA.Domain.Common;

namespace SGIAA.Domain.Identity;

public class Perfil : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }

    public ICollection<UsuarioPerfil> Usuarios { get; private set; } = new List<UsuarioPerfil>();
    public ICollection<PerfilPermissao> Permissoes { get; private set; } = new List<PerfilPermissao>();

    private Perfil() { }

    public Perfil(string nome, string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        Descricao = descricao;
    }

    public void Atualizar(string nome, string? descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        Descricao = descricao;
    }
}
